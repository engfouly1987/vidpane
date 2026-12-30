; Vidpane by AF4AI: one setup file, per user, no administrator rights needed
[Setup]
AppId=VidpaneApp
AppName=Vidpane
AppVersion=1.0
AppVerName=Vidpane 1.0
AppPublisher=AF4AI
AppPublisherURL=https://af4ai.com
AppSupportURL=https://github.com/engfouly1987/vidpane
VersionInfoCompany=AF4AI
VersionInfoDescription=Vidpane Setup
VersionInfoVersion=1.0.0.0
DefaultDirName={localappdata}\Programs\Vidpane
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
DisableDirPage=yes
MinVersion=10.0
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
AppMutex=VidpaneRunning
SetupIconFile=..\src\icon.ico
WizardImageFile=wizard.bmp
WizardSmallImageFile=wizard-small.bmp
UninstallDisplayIcon={app}\Vidpane.exe
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
OutputDir=..\dist
OutputBaseFilename=Vidpane-Setup

[Languages]
Name: "ar"; MessagesFile: "compiler:Languages\Arabic.isl"; InfoBeforeFile: "about-ar.txt"
Name: "en"; MessagesFile: "compiler:Default.isl"; InfoBeforeFile: "about-en.txt"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"

; Files are listed one by one so the private "data" folder can never be packed.
[Files]
Source: "..\build\Vidpane\Vidpane.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\src\icon.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\src\page.js"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\lib\Microsoft.Web.WebView2.Core.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\lib\Microsoft.Web.WebView2.WinForms.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\lib\WebView2Loader.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion
Source: "..\lib\LICENSE-WebView2.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Vidpane"; Filename: "{app}\Vidpane.exe"
Name: "{autodesktop}\Vidpane"; Filename: "{app}\Vidpane.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Vidpane.exe"; Description: "{cm:LaunchProgram,Vidpane}"; Flags: nowait postinstall skipifsilent

; Removing the app also removes the saved sign-in.
[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\Vidpane"
