@echo off
rem Needs Visual Studio 2019 Build Tools (C++). Run from a normal command prompt.
setlocal
cd /d "%~dp0"
if not exist build mkdir build
for %%f in (Cell.cpp Cell.h Score.cpp Score.h Minefield.cpp Minefield.h SLList.cpp SLList.h DBlock.cpp DBlock.h Network.h) do copy /y ..\..\src\%%f build\ >nul
copy /y main.cpp build\ >nul
copy /y multimine.h build\ >nul
powershell -NoProfile -Command "function Cut($f,$r,$o){$t=Get-Content ('..\..\src\'+$f); ($r|%%{$t[($_[0]-1)..($_[1]-1)]})|Set-Content ('build\'+$o)}; Cut 'GameController.cpp' @(@(106,156),@(203,208)) 'gc.inc'; Cut 'GameControllerServer.cpp' @(,@(154,201)) 'gcs.inc'; Cut 'GameControllerClient.cpp' @(,@(299,361)) 'gcc.inc'"
call "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\BuildTools\VC\Auxiliary\Build\vcvars32.bat" >nul 2>nul
cd build
cl /nologo /MP4 /D_USE_MATH_DEFINES /EHsc /O1 /Zc:forScope- /permissive /w /D_CRT_SECURE_NO_WARNINGS main.cpp Cell.cpp Score.cpp Minefield.cpp SLList.cpp DBlock.cpp /Fe:rules.exe >build.log 2>&1 || (type build.log & exit /b 1)
.\rules.exe
