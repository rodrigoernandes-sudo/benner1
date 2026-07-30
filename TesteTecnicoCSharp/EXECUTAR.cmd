@echo off
setlocal
cd /d "%~dp0"
call "%~dp0COMPILAR.cmd"
if errorlevel 1 exit /b %ERRORLEVEL%
start "" "%~dp0WpfApp\bin\Debug\net46\WpfApp.exe"
exit /b 0
