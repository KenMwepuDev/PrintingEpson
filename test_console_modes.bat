@echo off
echo Testing different console modes...
echo.

echo ========================================
echo Test 1: Normal mode (console visible)
echo ========================================
echo This will show the console window with all output.
echo Press any key to start normal mode test...
pause > nul

cd PrintingEpson
start "Normal Mode" PrintingEpson.exe

echo.
echo Normal mode started in a separate window.
echo Press any key to start hidden console mode test...
pause > nul

echo.
echo ========================================
echo Test 2: Hidden console mode (-m flag)
echo ========================================
echo This should run without showing a console window.
echo The application will still work via HTTP but no console will be visible.
echo Press any key to start hidden mode test...
pause > nul

PrintingEpson.exe -m

echo.
echo Hidden console mode test completed.
pause
