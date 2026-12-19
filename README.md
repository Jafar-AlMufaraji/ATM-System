<div align="center">

# ATM System

Practice deposits and withdrawals with six fictional accounts. Review each transaction before confirming it, then reopen your latest receipts.

**[Download for Windows x64](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v2.0.0/ATM-System-v2.0.0-win-x64.exe)** · [Release notes](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v2.0.0) · [Original C++ edition](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v1.0.2)

<img src="docs/images/login.png" width="840" alt="Choose an account and enter its PIN with the on-screen keypad.">

</div>

## Try it in a minute

Run the unsigned executable directly on Windows x64. The download includes .NET and SQLite. No separate data file is required.

1. Select **Adam Kareem** and enter **1234**. Use the arrows to switch accounts and **Demo PIN** to see the selected PIN.
2. Deposit **$50** and confirm. A new account starts at $1,000, so the balance becomes $1,050.
3. Withdraw **$20** and confirm. Your balance should now be $1,030. Open a recent transaction to view its receipt.

| Account overview in light mode | Cash withdrawal in a narrow window |
| :---: | :---: |
| <img src="docs/images/light.png" width="570" alt="Balance and recent activity"> | <img src="docs/images/withdraw.png" width="230" alt="Quick amounts and numeric keypad"> |

[View a sample receipt](docs/images/receipt.png) · [View the visual identity](csharp/ATM-System.svg)

## Demo accounts

| Account | Name | PIN | Starting balance |
| --- | --- | --- | ---: |
| DEMO01 | Adam Kareem | 1234 | $1,000 |
| DEMO02 | Sara Ali | 4826 | $2,500 |
| DEMO03 | Omar Sami | 7351 | $750 |
| DEMO04 | Noor Hassan | 2964 | $5,200 |
| DEMO05 | Zaid Karim | 8517 | $12,500 |
| DEMO06 | Lina Abbas | 6439 | $350 |

The desktop edition saves balances and receipts locally in SQLite. Withdrawals must be multiples of $5. Deposits support cents. The demo PINs are public and the local database is unencrypted. Use fictional information only.

## Editions and source code

| Edition | Download | Build and test |
| --- | --- | --- |
| **v2.0.0** · C# Windows Forms | [Desktop EXE](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v2.0.0/ATM-System-v2.0.0-win-x64.exe) | [Visual Studio solution](csharp/ATM-System.slnx) · [Developer guide](csharp/) |
| **v1.0.2** · C++ console | [Console EXE](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v1.0.2/ATM-System-v1.0.2-win-x64.exe) | [Source](cpp/) · [Original instructions](https://github.com/Jafar-AlMufaraji/ATM-System/blob/v1.0.2/README.md) |

The two editions maintain separate balances. The original console version uses a local text file and calls the first account Demo Client.
