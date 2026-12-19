# ATM System

**v1.0.0 · First release · C++ console application for Windows**

Simulate an ATM session with a fictional account. Sign in, deposit funds, make withdrawals and check how the balance changes between sessions.

[Download for Windows x64](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v1.0.0/ATM-System-v1.0.0-win-x64.zip) · [Release notes](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v1.0.0) · [Source](cpp/ATM%20system.cpp)

## Try the demo

Extract the entire ZIP to a writable folder and double-click **ATM-System.exe**. Keep **Clients.txt** beside it. The unsigned executable includes the C++ runtime.

| Account number | PIN | Starting balance |
| --- | --- | ---: |
| `DEMO01` | `1234` | 1,000 |

### Example session

| Step | Menu choice | Input | Expected balance |
| --- | --- | --- | ---: |
| Check balance | 4 | | 1,000 |
| Deposit | 3 | 250 | 1,250 |
| Quick withdrawal | 1 | Option 3 for 100 | 1,150 |
| Normal withdrawal | 2 | 75 | 1,075 |

Confirm each transaction with **Y**. Choose **5** to log out. Close the console to quit. Extract a fresh copy of the ZIP into a new folder to reset the demo.

## Build with Visual Studio

1. Install Visual Studio Community 2026 with Desktop development with C++, the v145 toolset and a Windows SDK.
2. In [cpp](cpp/), copy `Clients.example.txt` to `Clients.txt` for the first run.
3. Open [ATM system.slnx](cpp/ATM%20system.slnx), select **Release** and **x64**, then press **Ctrl+F5**.

When launching from a terminal, run the program from the directory containing `Clients.txt`.

## Scope and limitations

This educational simulation stores account details and PINs in plain text. Use fictional data only. The local data file is excluded from Git.

Use numeric input for amounts and menu choices. Enter positive multiples of five for normal withdrawals. The program has limited input validation. Cancelling a transaction can cause the displayed balance to differ from the saved balance. Restart the demo to reload the saved account.
