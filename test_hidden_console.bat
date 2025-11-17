@echo off
echo Testing hidden console mode with -m flag...
echo.
echo This should run the application with hidden console window.
echo The application will start HTTP listener on port 8080 but no console window should be visible.
echo.
echo To test, you can send HTTP requests to:
echo   http://localhost:8080/?command=print
echo   http://localhost:8080/?command=status
echo.
echo Press Ctrl+C to stop the application.
echo.

cd PrintingEpson
PrintingEpson.exe -m

pause
