@echo off
echo Testing JavaPOS for EPSON TM-T20III
echo ====================================
echo.

cd PrintingEpson
dotnet run -- JavaPosTester

pause
