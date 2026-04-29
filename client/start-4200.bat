@echo off
echo Starting Angular app on port 4200...
echo.

REM Kill any existing Node.js processes
taskkill /F /IM node.exe 2>nul

REM Start Angular on port 4200
cd /d "d:\projects\Ecom\client"
ng serve --port 4200 --host localhost --open

pause
