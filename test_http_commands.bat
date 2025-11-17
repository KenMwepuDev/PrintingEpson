@echo off
echo Testing HTTP Listener Commands
echo =============================
echo.

echo Testing GET request with 'print' command...
curl -X GET "http://localhost:8080/?command=print"
echo.
echo.

echo Testing GET request with 'status' command...
curl -X GET "http://localhost:8080/?command=status"
echo.
echo.

echo Testing GET request with 'help' command...
curl -X GET "http://localhost:8080/?command=help"
echo.
echo.

echo Testing POST request with 'print_receipt' command...
curl -X POST "http://localhost:8080/" -d "print_receipt"
echo.
echo.

echo Testing POST request with unknown command...
curl -X POST "http://localhost:8080/" -d "unknown_command"
echo.
echo.

echo All tests completed!
pause
