# ATM System

A Windows Forms desktop simulation. Use fictional data only. The Show PIN button reveals the selected account's PIN. This prototype does not implement production authentication or encryption.

## Run

Open ATM-System.slnx in Visual Studio Community 2026 with the .NET desktop workload. Press F5. The app targets .NET 11 and uses Microsoft.Data.SqlClient.

Select a card with the arrows, enter its PIN and press Enter. The first account is 100001 with PIN 1234. Deposit amounts allow two decimal places. Cash withdrawals use multiples of $5. Review each transaction before confirming. Click one of the three latest entries to reopen its receipt. Escape cancels an operation or signs out from the account screen.

Start SQL Server before launching. Windows authentication targets the default local instance (.) or the instance specified by ATM_SYSTEM_SERVER. First launch creates ATMSystemV2, dbo.Accounts and dbo.Entries with the current Windows permissions. Balances use integer cents. Each balance update and receipt insert share one transaction. See the [setup and upgrade instructions](../README.md#run-the-sql-server-edition). The six starting balances are independent of the C++ text file. Account currency is USD.

## Visual identity

The gold bank emblem uses three pillars. The card features a wave of fine lines, drawn in code. Segoe UI is the interface typeface.

| Role | Dark | Light |
| --- | --- | --- |
| Background | #081329 | #f4f5ff |
| Surface | #152343 | #FFFFFF |
| Primary action | #F5CD75 | #F5CD75 |
| Number keys | #FFDF94 | #FFDF94 |
| Indigo | #322F76 | #4238AE |
| Primary text | #ffffff | #081329 |

The keyboard and balance panel stack when the client width falls below 1.09 times the height. Buttons are WinForms controls. Layout and drawing are implemented in Shell.cs and Art.cs.

## Verification

From this directory, run the following commands in a Windows desktop session. The checks use connection-local temporary tables in SQL Server tempdb and leave ATMSystemV2 untouched.

~~~powershell
dotnet build ATM-System.slnx -c Release
dotnet "ATMSystem/bin/Release/net11.0-windows/ATM System.dll" --check "$PWD/previews"
~~~
