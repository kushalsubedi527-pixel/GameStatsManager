@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo Install the .NET 10 SDK through Visual Studio Installer, then try again.
 pause
 exit /b 1
)
if not exist ".runtime\demo" mkdir ".runtime\demo"
if not exist ".runtime\demo\library.json" copy /y "samples\library.json" ".runtime\demo\library.json" >nul
echo Demo data is separate from your normal application data.
dotnet run --project "src\GameStats.Console\GameStats.Console.csproj" --configuration Release -- --data-dir ".runtime\demo"
set "GAMESTATS_EXIT=%ERRORLEVEL%"
pause
exit /b %GAMESTATS_EXIT%
