@echo off
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo csc.exe not found. Install .NET Framework 4.x.
  exit /b 1
)
"%CSC%" -nologo -target:winexe -out:ResumeStudio.exe ^
  -r:System.dll -r:System.Core.dll -r:System.Drawing.dll -r:System.Windows.Forms.dll ^
  src\Json.cs src\Model.cs src\Lang.cs src\HtmlGenerator.cs src\MainForm.cs src\MainForm.Designer.cs src\Program.cs
if errorlevel 1 (
  echo BUILD FAILED
  exit /b 1
)
echo BUILD OK: ResumeStudio.exe
