using System.Text.Json.Serialization;

namespace PrintingEpson.Models;

public class PrintRequest
{
    [JsonPropertyName("command")]
    public string Command { get; set; } = string.Empty;
    
    [JsonPropertyName("receipt")]
    public ReceiptData? Receipt { get; set; }
}

public class ReceiptData
{
    // Organization information (top left)
    [JsonPropertyName("organisationName")]
    public string OrganisationName { get; set; } = string.Empty;
    
    [JsonPropertyName("adresse1")]
    public string Adresse1 { get; set; } = string.Empty;
    
    [JsonPropertyName("adresse2")]
    public string Adresse2 { get; set; } = string.Empty;
    
    [JsonPropertyName("phone1")]
    public string Phone1 { get; set; } = string.Empty;
    
    [JsonPropertyName("phone2")]
    public string Phone2 { get; set; } = string.Empty;
    
    [JsonPropertyName("rccm")]
    public string RCCM { get; set; } = string.Empty;
    
    [JsonPropertyName("idOrganisation")]
    public string IdOrganisation { get; set; } = string.Empty;
    
    [JsonPropertyName("numeroImpot")]
    public string NumeroImpot { get; set; } = string.Empty;
    
    // Logo organization (top right)
    [JsonPropertyName("logoPath")]
    public string LogoPath { get; set; } = "images/logo.png";
    
    // Section 2 (top)
    [JsonPropertyName("tableName")]
    public string TableName { get; set; } = string.Empty;
    
    [JsonPropertyName("date")]
    public DateTime Date { get; set; } = DateTime.Now;
    
    [JsonPropertyName("time")]
    public DateTime Time { get; set; } = DateTime.Now;
    
    // Items array
    [JsonPropertyName("items")]
    public List<ReceiptItemData> Items { get; set; } = new List<ReceiptItemData>();
    
    // Totals (under array to the right)
    [JsonPropertyName("total")]
    public decimal Total { get; set; }
    
    [JsonPropertyName("netTotal")]
    public decimal NetTotal { get; set; }
    
    // Bottom center
    [JsonPropertyName("thanksMessage")]
    public string ThanksMessage { get; set; } = string.Empty;
}

public class ReceiptItemData
{
    // Column 1: Product Name
    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;
    
    // Column 2: Price
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    
    // Column 3: Qte (Quantity)
    [JsonPropertyName("qte")]
    public int Qte { get; set; }
    
    // Column 4: Total
    [JsonPropertyName("total")]
    public decimal Total => Qte * Price;
}
