@echo off
echo Testing Logo Loading Functionality
echo ==================================
echo.

echo Starting the application in HTTP mode...
start /B dotnet run -- --http-only

echo Waiting for application to start...
timeout /t 3 /nobreak > nul

echo Testing logo with example_print_request.json...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d @example_print_request.json

echo.
echo.
echo Testing logo with test_receipt_format.json...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d @test_receipt_format.json

echo.
echo.
echo Testing logo with test_complete_receipt.json...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d @test_complete_receipt.json

echo.
echo.
echo All logo tests completed!
echo Check the console output for logo loading messages.
pause
