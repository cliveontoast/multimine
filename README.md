# Multimine

Multiplayer Minesweeper for Windows, by Clive Gout (2003 to 2007).
Several players share one minefield over the network and race to score.

**This release:** the C# port, last snapshot (Dec 2007, Visual Studio 2008), rebuilt with modern Visual Studio tools in 2026.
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
| Apr 2007 | 27 (Apr 2007 edits) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v27-2007-04/bin/multimine.exe) |
| 12 Apr 2007 | 28 | C# | [bin folder](https://github.com/cliveontoast/multimine/tree/release/csharp-v28/bin) |
| 27 Apr 2007 | 28 | C# | [bin folder](https://github.com/cliveontoast/multimine/tree/release/csharp-2007-04-27/bin) |
| 29 Apr 2007 | 28 | C# | [bin folder](https://github.com/cliveontoast/multimine/tree/release/csharp-2007-04-29/bin) |
| 20 May 2007 | 28 | C# | [bin folder](https://github.com/cliveontoast/multimine/tree/release/csharp-2007-05-20/bin) |
| Dec 2007 | **28 (2.0.0)** (this release) | C# | [bin folder](https://github.com/cliveontoast/multimine/tree/release/csharp-2007-12-24/bin) |

C++ builds are one file. C# builds need every file in their `bin/` folder
and .NET Framework 4, which is part of Windows 10 and 11.

## Building

Needs the VS 2019 Build Tools or Visual Studio 2022 (.NET desktop):

    msbuild csharp\multimine\multimine.csproj -p:Configuration=Release

## Licence

MIT, see [LICENSE](LICENSE).
