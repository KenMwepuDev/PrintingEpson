namespace PrintingEpson.Models;

public class Receipt
{
    // Organization information (top left)
    public string OrganisationName { get; set; } = string.Empty;
    public string Adresse1 { get; set; } = string.Empty;
    public string Adresse2 { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
    public string RCCM { get; set; } = string.Empty;
    public string IdOrganisation { get; set; } = string.Empty;
    public string NumeroImpot { get; set; } = string.Empty;
    
    // Logo organization (top right)
    public string LogoPath { get; set; } = "images/logo.png";
    
    // Section 2 (top)
    public string TableName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public DateTime Time { get; set; } = DateTime.Now;
    
    // Items array
    public List<ReceiptItem> Items { get; set; } = new();
    
    // Totals (under array to the right)
    public decimal Total { get; set; }
    public decimal NetTotal { get; set; }
    
    // Bottom center
    public string ThanksMessage { get; set; } = string.Empty;
}
