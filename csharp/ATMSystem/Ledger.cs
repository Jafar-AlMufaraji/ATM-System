using Microsoft.Data.SqlClient;
using System.Globalization;


namespace ATMSystem;

internal record Account(string Name, string Pin, int Amount);
internal record Entry(string Id, int Owner, long Change, long Balance, DateTime Date);

internal sealed class Ledger : IDisposable
{
    internal static readonly Account[] People = [
        new("Adam Kareem","1234",1000),new("Sara Ali","4826",2500),
        new("Omar Sami","7351",750),new("Noor Hassan","2964",5200),
        new("Zaid Karim","8517",12500),new("Lina Abbas","6439",350)];
    readonly SqlConnection db;
    readonly string accounts, entries;
    public Ledger(bool testing = false)
    {
        string server = Environment.GetEnvironmentVariable("ATM_SYSTEM_SERVER") ?? ".";
        var cs = new SqlConnectionStringBuilder { DataSource = server, IntegratedSecurity = true, InitialCatalog = "ATMSystemV2", ConnectTimeout = 6, TrustServerCertificate = server == "." || server.StartsWith(@".\") };
        if (testing) cs.InitialCatalog = "tempdb";
        db = new SqlConnection(cs.ConnectionString);
        try
        {
            try { db.Open(); }
            catch (SqlException ex) when (!testing && ex.Number == 4060)
            {
                cs.InitialCatalog = "master";
                using var admin = new SqlConnection(cs.ConnectionString);
                admin.Open();
                using var create = admin.CreateCommand();
                create.CommandText = "IF DB_ID(N'ATMSystemV2') IS NULL CREATE DATABASE [ATMSystemV2]";
                create.ExecuteNonQuery();
                SqlConnection.ClearPool(db);
                db.Open();
            }
            accounts = testing ? "#Accounts" : "dbo.Accounts";
            entries = testing ? "#Entries" : "dbo.Entries";
            Initialize(testing);
        }
        catch { db.Dispose(); throw; }
    }
    void Initialize(bool testing)
    {
        using var tx = db.BeginTransaction(System.Data.IsolationLevel.Serializable);
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        // Only fixed internal table identifiers are interpolated.
        string ddl = $"""
            CREATE TABLE {accounts} (OwnerId int NOT NULL PRIMARY KEY CHECK(OwnerId BETWEEN 0 AND 5),
                BalanceCents bigint NOT NULL CHECK(BalanceCents BETWEEN 0 AND 99999999999));
            CREATE TABLE {entries} (Seq bigint IDENTITY PRIMARY KEY, ReceiptId varchar(64) NOT NULL UNIQUE,
                OwnerId int NOT NULL, DeltaCents bigint NOT NULL, BalanceCents bigint NOT NULL, Created nvarchar(50) NOT NULL);
            CREATE INDEX IX_Owner_Seq ON {entries}(OwnerId,Seq DESC);
            """;
        if (!testing)
        {
            cmd.CommandText = """
                DECLARE @rc int;
                EXEC @rc = sys.sp_getapplock @Resource='ATMSystemV2.Setup', @LockMode='Exclusive', @LockTimeout=5000;
                IF @rc < 0 THROW 51000, 'Account setup busy', 1;
                SELECT COUNT(*) FROM sys.tables WHERE name IN ('Accounts','Entries') AND schema_id=SCHEMA_ID('dbo');
                """;
            int found = (int)cmd.ExecuteScalar()!;
            if (found == 2)
            {
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.Accounts";
                if ((int)cmd.ExecuteScalar()! != People.Length) throw new InvalidOperationException("Incomplete account data.");
                tx.Commit(); return;
            }
            if (found != 0) throw new InvalidOperationException("Incomplete database schema.");
            ddl += " ALTER TABLE dbo.Entries ADD FOREIGN KEY(OwnerId) REFERENCES dbo.Accounts(OwnerId);";
        }
        cmd.CommandText = ddl; cmd.ExecuteNonQuery();
        for (int i = 0; i < People.Length; i++)
        {
            cmd.CommandText = $"INSERT INTO {accounts} (OwnerId,BalanceCents) VALUES (@i,@amount)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@i", i); cmd.Parameters.AddWithValue("@amount", People[i].Amount * 100L);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }
    public long Balance(int i)
    {
        using var c = db.CreateCommand();
        c.CommandText = $"SELECT BalanceCents FROM {accounts} WHERE OwnerId=@i";
        c.Parameters.AddWithValue("@i", i);
        return (long)c.ExecuteScalar()!;
    }
    public List<Entry> History(int i)
    {
        using var c = db.CreateCommand();
        c.CommandText = $"SELECT TOP(3) ReceiptId,DeltaCents,BalanceCents,Created FROM {entries} WHERE OwnerId=@i ORDER BY Seq DESC";
        c.Parameters.AddWithValue("@i", i);
        using var r = c.ExecuteReader();
        List<Entry> result = [];
        while (r.Read()) result.Add(new(r.GetString(0), i, r.GetInt64(1), r.GetInt64(2), DateTime.Parse(r.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        return result;
    }
    public Entry? Post(int i, long delta, string id)
    {
        if (delta == 0 || delta > 99999999 || delta < -99999999 || (delta < 0 && delta % 500 != 0)) return null;
        using var tx = db.BeginTransaction();
        using var c = db.CreateCommand(); c.Transaction = tx;
        c.Parameters.AddWithValue("@i", i); c.Parameters.AddWithValue("@d", delta);
        c.Parameters.Add("@id", System.Data.SqlDbType.VarChar, 64).Value = id;
        c.CommandText = $"""
            UPDATE {accounts} SET BalanceCents=BalanceCents+@d OUTPUT inserted.BalanceCents
            WHERE OwnerId=@i AND BalanceCents+@d BETWEEN 0 AND 99999999999
            AND NOT EXISTS(SELECT 1 FROM {entries} WITH (UPDLOCK,HOLDLOCK) WHERE ReceiptId=@id);
            """;
        if (c.ExecuteScalar() is not long total) return null;
        DateTime date = DateTime.Now;
        c.CommandText = $"INSERT INTO {entries} (ReceiptId,OwnerId,DeltaCents,BalanceCents,Created) VALUES (@id,@i,@d,@b,@time)";
        c.Parameters.AddWithValue("@b", total); c.Parameters.AddWithValue("@time", date.ToString("O", CultureInfo.InvariantCulture));
        c.ExecuteNonQuery(); tx.Commit();
        return new(id, i, delta, total, date);
    }
    public void Dispose() => db.Dispose();
}