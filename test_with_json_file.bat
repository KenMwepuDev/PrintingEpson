@echo off
echo Testing Print Request with JSON File
echo ===================================
echo.

echo Testing with example_print_request.json...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d @example_print_request.json
echo.
echo.

echo Testing with minimal JSON data...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d "{\"command\":\"print\",\"receipt\":{\"items\":[{\"name\":\"Test Item\",\"quantity\":1,\"price\":5.00,\"total\":5.00}],\"subtotal\":5.00,\"tax\":0.00,\"total\":5.00}}"
echo.
echo.

echo All tests completed!
pause
