# ATM System

**v1.0.2 · Six demo accounts · C++ console application for Windows**

Simulate an ATM session with any of six fictional accounts. Sign in, deposit funds, make withdrawals and check how the balance changes between sessions.

[Download for Windows x64](https://github.com/Jafar-AlMufaraji/ATM-System/releases/download/v1.0.2/ATM-System-v1.0.2-win-x64.exe) · [Release notes](https://github.com/Jafar-AlMufaraji/ATM-System/releases/tag/v1.0.2) · [Source](cpp/ATM%20system.cpp)

## Try the demo

Download the unsigned EXE to a new writable folder and run it. The C++ runtime is included. On first launch the program creates Clients.txt beside the EXE. It keeps existing accounts and balances if the file already exists. Try DEMO01 with PIN 1234.

| Account number | Name | PIN | Starting balance |
| --- | --- | --- | ---: |
| DEMO01 | Demo Client | 1234 | 1000 |
| DEMO02 | Sara Ali | 4826 | 2500 |
| DEMO03 | Omar Sami | 7351 | 750 |
| DEMO04 | Noor Hassan | 2964 | 5200 |
| DEMO05 | Zaid Karim | 8517 | 12500 |
| DEMO06 | Lina Abbas | 6439 | 350 |

### Example session with DEMO01

| Step | Menu choice | Input | Expected balance |
| --- | --- | --- | ---: |
| Check balance | 4 | | 1,000 |
| Deposit | 3 | 250 | 1,250 |
| Quick withdrawal | 1 | Option 3 for 100 | 1,150 |
| Normal withdrawal | 2 | 75 | 1,075 |

Confirm each transaction with **Y**. Choose **5** to log out. Close the console to quit. For a fresh demo, copy only the EXE to a new folder. To reuse previous balances, copy your existing Clients.txt beside the EXE before starting.

## Build with Visual Studio

1. Install Visual Studio Community 2026 with Desktop development with C++, the v145 toolset and a Windows SDK.
2. Open the solution folder. The sample records in cpp/Clients.example.txt are embedded in the executable.
3. Open [ATM system.slnx](cpp/ATM%20system.slnx), select **Release** and **x64**, then press **Ctrl+F5**.

The application uses the folder containing the executable, regardless of the terminal working directory. If the file is empty or malformed, back it up and try a fresh folder.

## Scope and limitations

This educational simulation stores account details and PINs in plain text. Use fictional data only. The local data file is excluded from Git.

Use numeric input for amounts and menu choices. Enter positive multiples of five for normal withdrawals. The program has limited input validation.
