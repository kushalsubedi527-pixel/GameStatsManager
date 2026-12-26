@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo Install the .NET 10 SDK through Visual Studio Installer, then try again.
 pause
 exit /b 1
)
:choose_folder
set "GAMESTATS_RECORDING_DIR=.runtime\recording-%RANDOM%-%RANDOM%"
if exist "%GAMESTATS_RECORDING_DIR%" goto choose_folder
mkdir "%GAMESTATS_RECORDING_DIR%"
if errorlevel 1 exit /b 1
set "GAMESTATS_RECORDING_ABS=%CD%\%GAMESTATS_RECORDING_DIR%"
>"%TEMP%\GameStats-Last-Recording-Directory.txt" echo %GAMESTATS_RECORDING_ABS%
echo Fresh disposable recording folder: %GAMESTATS_RECORDING_ABS%
echo This launch starts empty. Normal live data is separate.
echo Keep the displayed folder path to reopen the same records after exiting.
dotnet run --project "src\GameStats.Console\GameStats.Console.csproj" --configuration Release -- --data-dir "%GAMESTATS_RECORDING_ABS%"
set "GAMESTATS_EXIT=%ERRORLEVEL%"
echo Recording data folder: %GAMESTATS_RECORDING_ABS%
pause
exit /b %GAMESTATS_EXIT%
