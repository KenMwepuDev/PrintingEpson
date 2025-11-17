using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using PrintingEpson.Models;

namespace PrintingEpson.Services;

public class UsbPrinterService
{
    private readonly string _printerName;

    public UsbPrinterService(string printerName = "Epson TM-T20III Receipt")
    {
        _printerName = printerName;
    }

    public async Task PrintReceiptAsync(Receipt receipt)
    {
        var printDocument = new PrintDocument();
        printDocument.PrinterSettings.PrinterName = _printerName;
        
        // Set paper size for thermal receipt printer (80mm width)
        printDocument.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 315, 1000); // 80mm in hundredths of an inch
        printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

        var receiptData = GenerateReceiptData(receipt);
        
        printDocument.PrintPage += (sender, e) =>
        {
            var font = new Font("Courier New", 10, FontStyle.Regular);
            var brush = Brushes.Black;
            var yPosition = 10f;
            var lineHeight = font.GetHeight();

            // Split receipt data into lines and print each line
            var lines = receiptData.Split('\n');
            foreach (var line in lines)
            {
                e.Graphics?.DrawString(line, font, brush, 10, yPosition);
                yPosition += lineHeight;
            }
        };

        try
        {
            printDocument.Print();
            await Task.Delay(1000); // Wait for print job to complete
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to print receipt: {ex.Message}", ex);
        }
    }

    private string GenerateReceiptData(Receipt receipt)
    {
        var sb = new StringBuilder();
        
        // Organization header
        sb.AppendLine(CenterText(receipt.OrganisationName));
        sb.AppendLine(CenterText(receipt.Adresse1));
        sb.AppendLine(CenterText(receipt.Adresse2));
        sb.AppendLine(CenterText(receipt.Phone1));
        sb.AppendLine(CenterText(receipt.Phone2));
        sb.AppendLine();
        
        // Separator line
        sb.AppendLine(new string('=', 40));
        
        // Table and date info
        sb.AppendLine($"Table: {receipt.TableName}");
        sb.AppendLine($"Date: {receipt.Date:dd/MM/yyyy}");
        sb.AppendLine($"Time: {receipt.Time:HH:mm}");
        sb.AppendLine(new string('-', 40));
        
        // Items
        foreach (var item in receipt.Items)
        {
            sb.AppendLine($"{item.ProductName} x{item.Qte} @{item.Price:C} = {item.Total:C}");
        }
        
        sb.AppendLine(new string('-', 40));
        
        // Totals
        sb.AppendLine($"Total: {receipt.Total:C}");
        sb.AppendLine($"Net Total: {receipt.NetTotal:C}");
        
        // Footer
        if (!string.IsNullOrEmpty(receipt.ThanksMessage))
        {
            sb.AppendLine();
            sb.AppendLine(CenterText(receipt.ThanksMessage));
        }
        
        // Thank you message
        sb.AppendLine();
        sb.AppendLine(CenterText("Thank you for your business!"));
        
        return sb.ToString();
    }

    private string CenterText(string text)
    {
        const int lineWidth = 40;
        if (text.Length >= lineWidth) return text;
        
        var padding = (lineWidth - text.Length) / 2;
        return text.PadLeft(padding + text.Length);
    }

    public static List<string> GetAvailablePrinters()
    {
        var printers = new List<string>();
        foreach (string printerName in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
        {
            printers.Add(printerName);
        }
        return printers;
    }

    public static List<string> GetEpsonPrinters()
    {
        return GetAvailablePrinters()
            .Where(p => p.Contains("Epson", StringComparison.OrdinalIgnoreCase) || 
                       p.Contains("TM-T20III", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
