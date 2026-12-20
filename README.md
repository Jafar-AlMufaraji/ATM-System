<div align="center">

# ATM System

Practice deposits and withdrawals with six fictional accounts. Review each transaction before confirming it, then reopen your latest receipts.

**[Download for Windows x64](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v2.1.0/ATM-System-v2.1.0-win-x64.exe)** · [Release notes](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v2.1.0) · [Original C++ edition](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v1.0.3)

<img src="docs/images/login.png" width="840" alt="Choose an account and enter its PIN with the on-screen keypad.">

</div>

## Run the SQL Server edition

The Windows x64 executable includes .NET. **A running Microsoft SQL Server instance is required separately.** The app uses Windows authentication and connects to the default local instance (`.`). For a named instance such as SQL Server Express, set the Windows environment variable `ATM_SYSTEM_SERVER` to `.\SQLEXPRESS` before launching.

On first launch your Windows account needs permission to create the `ATMSystemV2` database and its tables. Alternatively, ask an administrator to create the database and grant the required schema and data permissions.

**Upgrading from [v2.0.1](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v2.0.1)?** The new database starts with six fictional accounts. The application does not import the old SQLite file automatically. Keep a backup of `%LOCALAPPDATA%\ATM System\accounts.db` if you need your previous history.

1. Select **Adam Kareem** and enter **1234**. Use the arrows to switch accounts and **Show PIN** to see the selected PIN.
2. Deposit **$50** and confirm. A new account starts at $1,000, so the balance becomes $1,050.
3. Withdraw **$20** and confirm. Your balance should now be $1,030. Open a recent transaction to view its receipt.

| Account overview in light mode | Cash withdrawal in a narrow window |
| :---: | :---: |
| <img src="docs/images/light.png" width="570" alt="Balance and recent activity"> | <img src="docs/images/withdraw.png" width="230" alt="Quick amounts and numeric keypad"> |

[View a sample receipt](docs/images/receipt.png) · [View the visual identity](csharp/ATM-System.svg)

## Accounts

| Account | Name | PIN | Starting balance |
| --- | --- | --- | ---: |
| 100001 | Adam Kareem | 1234 | $1,000 |
| 100002 | Sara Ali | 4826 | $2,500 |
| 100003 | Omar Sami | 7351 | $750 |
| 100004 | Noor Hassan | 2964 | $5,200 |
| 100005 | Zaid Karim | 8517 | $12,500 |
| 100006 | Lina Abbas | 6439 | $350 |

The desktop edition saves balances and receipts in SQL Server. Withdrawals must be multiples of $5. Deposits support cents. The account PINs are public. Use fictional information only.

## Editions and source code

| Edition | Download | Build and test |
| --- | --- | --- |
| **v2.1.0** · C# Windows Forms + SQL Server | [Desktop EXE](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v2.1.0/ATM-System-v2.1.0-win-x64.exe) | [Visual Studio solution](csharp/ATM-System.slnx) · [Developer guide](csharp/) |
| **v1.0.3** · C++ console | [Console EXE](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v1.0.3/ATM-System-v1.0.3-win-x64.exe) | [Source](cpp/) · [Account data](cpp/Clients.example.txt) |

The two editions maintain separate balances. The console edition stores balances in Clients.txt beside its executable.
