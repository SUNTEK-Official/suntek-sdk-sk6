@echo off
setlocal
cd /d "%~dp0"

set "CSC64=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "CSC32=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

set "ARCH=x64"
set "CSC=%CSC64%"
if /I "%1"=="x86" (
    set "ARCH=x86"
    set "CSC=%CSC32%"
) else if not exist "%CSC64%" (
    set "ARCH=x86"
    set "CSC=%CSC32%"
)

if not exist "%CSC%" (
    echo [ERROR] Could not find .NET Framework 4.x csc.exe at:
    echo   %CSC64%
    echo   %CSC32%
    pause
    exit /b 1
)

if not exist "out" mkdir "out"
echo Building SUNTEK SK6W Demo (%ARCH%) using %CSC%...

"%CSC%" /nologo /target:winexe /platform:%ARCH% /optimize+ ^
  /out:"out\SuntekSk6wDemo.exe" ^
  /reference:System.dll ^
  /reference:System.Drawing.dll ^
  /reference:System.Windows.Forms.dll ^
  "src\*.cs"

if errorlevel 1 (
    echo.
    echo [ERROR] Build failed. Check compiler messages above.
    pause
    exit /b 1
)

copy /Y "lib\%ARCH%\printer.sdk.dll" "out\printer.sdk.dll" >nul
if errorlevel 1 (
    echo [ERROR] Failed to copy lib\%ARCH%\printer.sdk.dll to out\.
    pause
    exit /b 1
)

echo Build succeeded: out\SuntekSk6wDemo.exe (%ARCH%)
start "" "out\SuntekSk6wDemo.exe"
endlocal
