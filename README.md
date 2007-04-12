# Multimine

Multiplayer Minesweeper for Windows, by Clive Gout (2003 to 2007).
Several players share one minefield over the network and race to score.

**This release:** version 27 with the Apr 2007 edits, the last C++ code, rebuilt with modern Visual Studio tools in 2026.
The built program is in [`bin/`](bin/).
This may not be the newest version: see [Releases](#releases).

## Releases

| Date | Version | Language | Download |
| --- | --- | --- | --- |
| 23 Jul 2003 | 0 (before networking) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v0-2003-07-23/bin/multimine.exe) |
| 2 Aug 2003 | 0 (first networking) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v0-2003-08-02-network/bin/multimine.exe) |
| Sep 2003 | 20 | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v20/bin/multimine.exe) |
| Oct 2003 | 22 | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v22/bin/multimine.exe) · [original 2003 build](https://github.com/cliveontoast/multimine/raw/release/v22/archives/2021-upload/multimine-22.zip) |
| Sep 2005 | 22 (Visual Studio .NET) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v22-vsnet/bin/multimine.exe) |
| Nov 2006 | 27 | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v27/bin/multimine.exe) |
| Apr 2007 | **27 (Apr 2007 edits)** (this release) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v27-2007-04/bin/multimine.exe) |

C++ builds are one file. C# builds need every file in their `bin/` folder
and .NET Framework 4, which is part of Windows 10 and 11.

## Building

Needs Visual Studio 2022 with "Desktop development with C++", or the VS 2019
Build Tools (add `-p:PlatformToolset=v142`):

    msbuild src\multimine-vs2022.sln -p:Configuration=Release -p:Platform=x86

It is 32-bit on purpose: the network messages are raw C structs, and a
64-bit build could not talk to the 2003 program.

## Licence

MIT, see [LICENSE](LICENSE).
