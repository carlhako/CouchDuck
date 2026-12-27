@echo off
rem Double-click to play in the headset. Start Quest Link first.
set PLAY=powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0tools\play.ps1"
%PLAY%
if errorlevel 1 (
  pause
  exit /b 1
)
echo.
echo Press any key in this window to stop the game.
pause >nul
%PLAY% -Stop
