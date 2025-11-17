@echo off
echo Starting Epson Printer in HTTP-Only Mode...
echo This will automatically select COM1 and start the HTTP listener.
echo Press Ctrl+C to stop the service.
echo.
dotnet run -- --http-only
pause
