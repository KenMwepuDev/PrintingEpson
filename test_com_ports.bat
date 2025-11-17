@echo off
echo Testing COM Ports for EPSON TM-T20III
echo =====================================
echo.

cd PrintingEpson
dotnet run -- ComPortTester

pause
