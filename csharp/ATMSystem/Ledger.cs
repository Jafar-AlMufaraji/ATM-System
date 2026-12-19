using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Security.Cryptography;

namespace ATMSystem;

internal record Account(string Name, string Pin, int Amount);
internal record Entry(string Id, int Owner, long Change, long Balance, DateTime Date);

internal sealed class Ledger : IDisposable
{
    internal static readonly Account[] People = [
        new("Adam Kareem","1234",1000),new("Sara Ali","4826",2500),
        new("Omar Sami","7351",750),new("Noor Hassan","2964",5200),
        new("Zaid Karim","8517",12500),new("Lina Abbas","6439",350)];
    readonly SqliteConnection db;
    public Ledger(string path)
    {
        db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
        db.Open();
        using var c = db.CreateCommand();
        c.CommandText = """
            CREATE TABLE IF NOT EXISTS accounts(owner INTEGER PRIMARY KEY, balance INTEGER NOT NULL CHECK(balance BETWEEN 0 AND 99999999999));
            CREATE TABLE IF NOT EXISTS entries(id TEXT PRIMARY KEY, owner INTEGER, delta INTEGER, balance INTEGER, created TEXT);
            """;
        c.ExecuteNonQuery();
        for (int i = 0; i < People.Length; i++)
        {
            c.CommandText = "INSERT OR IGNORE INTO accounts VALUES ($i,$amount)";
            c.Parameters.Clear();
            c.Parameters.AddWithValue("$i", i); c.Parameters.AddWithValue("$amount", People[i].Amount * 100);
            c.ExecuteNonQuery();
        }
    }
    public long Balance(int i)
    {
        using var c = db.CreateCommand();
        c.CommandText = "SELECT balance FROM accounts WHERE owner=$i";
        c.Parameters.AddWithValue("$i", i);
        return (long)c.ExecuteScalar()!;
    }
    public List<Entry> History(int i)
    {
        using var c = db.CreateCommand();
        c.CommandText = "SELECT id,delta,balance,created FROM entries WHERE owner=$i ORDER BY rowid DESC LIMIT 3";
        c.Parameters.AddWithValue("$i", i);
        using var reader = c.ExecuteReader();
        List<Entry> entries = [];
        while (reader.Read()) entries.Add(new(reader.GetString(0), i, reader.GetInt64(1), reader.GetInt64(2), DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        return entries;
    }
    public Entry? Post(int i, long delta, string id)
    {
        if (delta == 0 || delta > 99999999 || delta < -99999999 || (delta < 0 && delta % 500 != 0)) return null;
        using var tx = db.BeginTransaction();
        using var c = db.CreateCommand(); c.Transaction = tx;
        c.Parameters.AddWithValue("$i", i); c.Parameters.AddWithValue("$d", delta); c.Parameters.AddWithValue("$id", id);
        c.CommandText = "UPDATE accounts SET balance=balance+$d WHERE owner=$i AND balance+$d BETWEEN 0 AND 99999999999 AND NOT EXISTS(SELECT 1 FROM entries WHERE id=$id) RETURNING balance";
        if (c.ExecuteScalar() is not long total) return null;
        DateTime date = DateTime.Now;
        c.CommandText = "INSERT INTO entries VALUES ($id,$i,$d,$b,$time)";
        c.Parameters.AddWithValue("$b", total); c.Parameters.AddWithValue("$time", date.ToString("O", CultureInfo.InvariantCulture));
        c.ExecuteNonQuery(); tx.Commit();
        return new(id, i, delta, total, date);
    }
    public void Dispose() => db.Dispose();
}