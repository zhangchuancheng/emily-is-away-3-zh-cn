@echo off
setlocal DisableDelayedExpansion
cd /d "%~dp0play" || goto missing
if not exist "Emily3.exe" goto missing
if not exist "Emily3_Data\Managed\FacenookZH.dll" goto missing
if not exist "Emily3_Data\Managed\BridgeZH.dll" goto missing
if not exist "zh\fonts\han-00.sdf" goto missing
if not exist "zh\ui.tsv" goto missing
start "" "%CD%\Emily3.exe"
exit /b 0
:missing
echo Please run Install.cmd first.
if not defined EMILY_ZH_QUIET pause
exit /b 1
