@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo Install the .NET 10 SDK through Visual Studio Installer, then try again.
 pause
 exit /b 1
)
dotnet test "tests\GameStats.Tests\GameStats.Tests.csproj" -m:1 --configuration Release --collect:"XPlat Code Coverage" --logger "trx;LogFileName=windows-results.trx" --results-directory "evidence\windows-tests"
set "GAMESTATS_EXIT=%ERRORLEVEL%"
pause
exit /b %GAMESTATS_EXIT%
