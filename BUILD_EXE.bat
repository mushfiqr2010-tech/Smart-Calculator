@echo off
setlocal
echo ========================================
echo   Building Smart Calculator for Windows
echo ========================================
where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 8 SDK was not found.
  echo Install it from https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
dotnet publish "%~dp0SmartCalculator.csproj" -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
if errorlevel 1 (
  echo Build failed. Check the error above.
  pause
  exit /b 1
)
echo.
echo SUCCESS! Your EXE is here:
echo %~dp0bin\Release\net8.0-windows\win-x64\publish\SmartCalculator.exe
pause
