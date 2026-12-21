Unicode true
!include "MUI2.nsh"
Name "DirecTV SHEF IP Control 1.2.0.999"
OutFile "C:\OpenCode\DirecTVSHEF\dist\DirecTVSHEFPluginSetup_v1.2.0.999.exe"
InstallDir "$PROGRAMFILES\Team MediaPortal\DirecTV SHEF"
RequestExecutionLevel admin
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_LANGUAGE "English"
Section "DirecTV SHEF TV Server plugin"
  IfFileExists "$PROGRAMFILES64\Team MediaPortal\MediaPortal TV Server\plugins\*.*" 0 +2
    SetOutPath "$PROGRAMFILES64\Team MediaPortal\MediaPortal TV Server\plugins"
    File "C:\OpenCode\DirecTVSHEF\bin\Release\DirecTV_SHEF.dll"
  IfFileExists "$PROGRAMFILES32\Team MediaPortal\MediaPortal TV Server\plugins\*.*" 0 +2
    SetOutPath "$PROGRAMFILES32\Team MediaPortal\MediaPortal TV Server\plugins"
    File "C:\OpenCode\DirecTVSHEF\bin\Release\DirecTV_SHEF.dll"
  SetOutPath "$INSTDIR"
  WriteUninstaller "$INSTDIR\uninst.exe"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\DirecTV SHEF" "DisplayName" "DirecTV SHEF IP Control 1.2.0.999"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\DirecTV SHEF" "DisplayVersion" "1.2.0.999"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\DirecTV SHEF" "UninstallString" "$INSTDIR\uninst.exe"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\DirecTV SHEF" "Publisher" "marirs/ajp8164 / 1.39 port by gheitmann"
SectionEnd
Section "Uninstall"
  Delete "$PROGRAMFILES64\Team MediaPortal\MediaPortal TV Server\plugins\DirecTV_SHEF.dll"
  Delete "$PROGRAMFILES32\Team MediaPortal\MediaPortal TV Server\plugins\DirecTV_SHEF.dll"
  RMDir /r "$INSTDIR"
  DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\DirecTV SHEF"
SectionEnd
