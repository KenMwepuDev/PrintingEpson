@echo off
echo Testing JSON Print Request with Receipt Data
echo ===========================================
echo.

echo Testing simple print command (GET)...
curl -X GET "http://localhost:8080/?command=print"
echo.
echo.

echo Testing simple print command (POST)...
curl -X POST "http://localhost:8080/" -d "print"
echo.
echo.

echo Testing JSON print request with custom receipt data...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d "{\"command\":\"print\",\"receipt\":{\"storeName\":\"My Custom Store\",\"storeAddress\":\"123 Main St, City, State\",\"storePhone\":\"(555) 123-4567\",\"receiptNumber\":\"R20241201001\",\"date\":\"2024-12-01T10:30:00\",\"items\":[{\"name\":\"Coffee\",\"quantity\":2,\"price\":3.50,\"total\":7.00},{\"name\":\"Sandwich\",\"quantity\":1,\"price\":8.99,\"total\":8.99}],\"subtotal\":15.99,\"tax\":1.28,\"total\":17.27,\"footerMessage\":\"Thank you for your business!\"}}"
echo.
echo.

echo Testing JSON print request with minimal data...
curl -X POST "http://localhost:8080/" ^
  -H "Content-Type: application/json" ^
  -d "{\"command\":\"print\",\"receipt\":{\"items\":[{\"name\":\"Test Item\",\"quantity\":1,\"price\":10.00,\"total\":10.00}],\"subtotal\":10.00,\"tax\":0.00,\"total\":10.00}}"
echo.
echo.

echo Testing status command...
curl -X GET "http://localhost:8080/?command=status"
echo.
echo.

echo All tests completed!
pause
