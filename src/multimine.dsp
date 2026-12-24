# Microsoft Developer Studio Project File - Name="multimine" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Application" 0x0101

CFG=multimine - Win32 Debug
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "multimine.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "multimine.mak" CFG="multimine - Win32 Debug"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "multimine - Win32 Release" (based on "Win32 (x86) Application")
!MESSAGE "multimine - Win32 Debug" (based on "Win32 (x86) Application")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""
# PROP Scc_LocalPath ""
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "multimine - Win32 Release"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "Release"
# PROP BASE Intermediate_Dir "Release"
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "Release"
# PROP Intermediate_Dir "Release"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /YX /FD /c
# ADD CPP /nologo /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /YX /FD /c
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0xc09 /d "NDEBUG"
# ADD RSC /l 0xc09 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /subsystem:windows /machine:I386
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /subsystem:windows /machine:I386

!ELSEIF  "$(CFG)" == "multimine - Win32 Debug"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "Debug"
# PROP BASE Intermediate_Dir "Debug"
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "Debug"
# PROP Intermediate_Dir "Debug"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /YX /FD /GZ /c
# ADD CPP /nologo /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /YX /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0xc09 /d "_DEBUG"
# ADD RSC /l 0xc09 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /subsystem:windows /debug /machine:I386 /pdbtype:sept
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /subsystem:windows /debug /machine:I386 /pdbtype:sept

!ENDIF 

# Begin Target

# Name "multimine - Win32 Release"
# Name "multimine - Win32 Debug"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\BlockGUI.cpp
# End Source File
# Begin Source File

SOURCE=.\Cell.cpp
# End Source File
# Begin Source File

SOURCE=.\CellGUI.cpp
# End Source File
# Begin Source File

SOURCE=.\DBlock.cpp
# End Source File
# Begin Source File

SOURCE=.\DBlockGUI.cpp
# End Source File
# Begin Source File

SOURCE=.\DigitalDisplay.cpp
# End Source File
# Begin Source File

SOURCE=.\DigitalDisplayGUI.cpp
# End Source File
# Begin Source File

SOURCE=.\Digits.cpp
# End Source File
# Begin Source File

SOURCE=.\GameController.cpp
# End Source File
# Begin Source File

SOURCE=.\GameControllerClient.cpp
# End Source File
# Begin Source File

SOURCE=.\GameControllerServer.cpp
# End Source File
# Begin Source File

SOURCE=.\GUI.cpp
# End Source File
# Begin Source File

SOURCE=.\ListeningSocket.cpp
# End Source File
# Begin Source File

SOURCE=.\Minefield.cpp
# End Source File
# Begin Source File

SOURCE=.\MinefieldGUI.cpp
# End Source File
# Begin Source File

SOURCE=.\MMPSocket.cpp
# End Source File
# Begin Source File

SOURCE=.\multimine.cpp
# End Source File
# Begin Source File

SOURCE=.\Network.cpp
# End Source File
# Begin Source File

SOURCE=.\Player.cpp
# End Source File
# Begin Source File

SOURCE=.\Score.cpp
# End Source File
# Begin Source File

SOURCE=.\Script1.rc
# End Source File
# Begin Source File

SOURCE=.\SLList.cpp
# End Source File
# Begin Source File

SOURCE=.\Smilie.cpp
# End Source File
# Begin Source File

SOURCE=.\SmilieGUI.cpp
# End Source File
# Begin Source File

SOURCE=.\Topbar.cpp
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\BlockGUI.h
# End Source File
# Begin Source File

SOURCE=.\Cell.h
# End Source File
# Begin Source File

SOURCE=.\CellGUI.h
# End Source File
# Begin Source File

SOURCE=.\DBlock.h
# End Source File
# Begin Source File

SOURCE=.\DBlockGUI.h
# End Source File
# Begin Source File

SOURCE=.\DigitalDisplay.h
# End Source File
# Begin Source File

SOURCE=.\DigitalDisplayGUI.h
# End Source File
# Begin Source File

SOURCE=.\Digits.h
# End Source File
# Begin Source File

SOURCE=.\Exception.h
# End Source File
# Begin Source File

SOURCE=.\GameController.h
# End Source File
# Begin Source File

SOURCE=.\GameControllerClient.h
# End Source File
# Begin Source File

SOURCE=.\GameControllerServer.h
# End Source File
# Begin Source File

SOURCE=.\GUI.h
# End Source File
# Begin Source File

SOURCE=.\ListeningSocket.h
# End Source File
# Begin Source File

SOURCE=.\Minefield.h
# End Source File
# Begin Source File

SOURCE=.\MinefieldGUI.h
# End Source File
# Begin Source File

SOURCE=.\MMPSocket.h
# End Source File
# Begin Source File

SOURCE=.\multimine.h
# End Source File
# Begin Source File

SOURCE=.\Network.h
# End Source File
# Begin Source File

SOURCE=.\Player.h
# End Source File
# Begin Source File

SOURCE=.\Score.h
# End Source File
# Begin Source File

SOURCE=.\SLList.h
# End Source File
# Begin Source File

SOURCE=.\Smilie.h
# End Source File
# Begin Source File

SOURCE=.\SmilieGUI.h
# End Source File
# Begin Source File

SOURCE=.\Topbar.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=.\bitmaps\cell_bomb.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_eight.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_five.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_flagged.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_four.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_one.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_seven.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_six.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_three.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_two.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\cell_wrong_bomb.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\dash.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\dead.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\eight.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\five.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\four.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\icon1.ico
# End Source File
# Begin Source File

SOURCE=.\icon1.ico
# End Source File
# Begin Source File

SOURCE=.\bitmaps\icon2.ico
# End Source File
# Begin Source File

SOURCE=.\bitmaps\icon3.ico
# End Source File
# Begin Source File

SOURCE=.\bitmaps\icon4.ico
# End Source File
# Begin Source File

SOURCE=.\bitmaps\icon5.ico
# End Source File
# Begin Source File

SOURCE=.\bitmaps\icon6.ico
# End Source File
# Begin Source File

SOURCE=.\bitmaps\luigi.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\nine.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\nothing.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\one.bmp
# End Source File
# Begin Source File

SOURCE=.\resource.h
# End Source File
# Begin Source File

SOURCE=.\bitmaps\scared.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\seven.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\shades.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\six.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\smile.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\three.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\two.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\year1.bmp
# End Source File
# Begin Source File

SOURCE=.\bitmaps\zero.bmp
# End Source File
# End Group
# Begin Source File

SOURCE="D:\Microsoft SDK\Lib\WS2_32.Lib"
# End Source File
# End Target
# End Project
