using Microsoft.Extensions.Configuration;

namespace PrintingEpson.Services;

public class ConfigurationService
{
    private readonly IConfiguration _configuration;

    public ConfigurationService()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        
        _configuration = builder.Build();
    }

    public PrinterSettings GetPrinterSettings()
    {
        return _configuration.GetSection("PrinterSettings").Get<PrinterSettings>() ?? new PrinterSettings();
    }

    public ReceiptSettings GetReceiptSettings()
    {
        return _configuration.GetSection("ReceiptSettings").Get<ReceiptSettings>() ?? new ReceiptSettings();
    }
}

public class PrinterSettings
{
    public string ConnectionType { get; set; } = "USB";
    public string DefaultPort { get; set; } = "COM1";
    public string DefaultPrinterName { get; set; } = "Epson TM-T20III Receipt";
    public int BaudRate { get; set; } = 9600;
    public int DataBits { get; set; } = 8;
    public string Parity { get; set; } = "None";
    public string StopBits { get; set; } = "One";
}

public class ReceiptSettings
{
    public decimal DefaultTaxRate { get; set; } = 0.08m;
    public string StoreName { get; set; } = "My Store";
    public string StoreAddress { get; set; } = "123 Main Street, City, State 12345";
    public string StorePhone { get; set; } = "(555) 123-4567";
    public string FooterMessage { get; set; } = "Thank you for your business!";
}
