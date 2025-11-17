namespace PrintingEpson.Models;

public class ReceiptItem
{
    // Column 1: Product Name
    public string ProductName { get; set; } = string.Empty;
    
    // Column 2: Price
    public decimal Price { get; set; }
    
    // Column 3: Qte (Quantity)
    public int Qte { get; set; }
    
    // Column 4: Total
    public decimal Total => Qte * Price;
}
