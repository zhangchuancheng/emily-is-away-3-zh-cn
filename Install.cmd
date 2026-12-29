@echo off
setlocal DisableDelayedExpansion
cd /d "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo The Windows .NET Framework 4 compiler is missing.
  goto failed
)
if not exist build mkdir build
copy /Y /B "lib\Mono.Cecil.dll" "build\Mono.Cecil.dll" >nul || goto failed
"%CSC%" /nologo /codepage:65001 /optimize+ /out:build\Install.exe /reference:build\Mono.Cecil.dll src\Install.cs src\Patch.cs || goto failed
build\Install.exe "%~1"
if errorlevel 1 goto failed
if not defined EMILY_ZH_QUIET pause
exit /b 0
:failed
if not defined EMILY_ZH_QUIET pause
exit /b 1
