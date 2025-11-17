using System.Runtime.InteropServices;
using System.Text;
using PrintingEpson.Models;

namespace PrintingEpson.Services;

public class JavaPosService
{
    private const string JavaPosDll = "jpos.dll"; // JavaPOS DLL
    private IntPtr _printerHandle = IntPtr.Zero;
    private bool _isOpen = false;

    // JavaPOS DLL imports
    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_Open(string logicalName, out IntPtr handle);

    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_Close(IntPtr handle);

    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_Claim(IntPtr handle, int timeout);

    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_Release(IntPtr handle);

    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_PrintNormal(IntPtr handle, int station, string data);

    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_CutPaper(IntPtr handle, int percentage);

    [DllImport(JavaPosDll, CallingConvention = CallingConvention.StdCall)]
    private static extern int JPOS_GetState(IntPtr handle, out int state);

    public async Task PrintReceiptAsync(Receipt receipt)
    {
        try
        {
            // Try to find EPSON printer using JavaPOS
            var printerName = FindEpsonPrinter();
            if (string.IsNullOrEmpty(printerName))
            {
                throw new InvalidOperationException("No EPSON printer found with JavaPOS");
            }

            Console.WriteLine($"Using JavaPOS printer: {printerName}");

            // Open printer
            int result = JPOS_Open(printerName, out _printerHandle);
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to open JavaPOS printer: {result}");
            }

            _isOpen = true;

            // Claim printer
            result = JPOS_Claim(_printerHandle, 10000); // 10 second timeout
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to claim JavaPOS printer: {result}");
            }

            // Check printer state
            result = JPOS_GetState(_printerHandle, out int state);
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to get printer state: {result}");
            }

            Console.WriteLine($"Printer state: {state}");

            // Generate and print receipt
            var receiptData = GenerateReceiptData(receipt);
            
            // Print receipt
            result = JPOS_PrintNormal(_printerHandle, 0, receiptData);
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to print receipt: {result}");
            }

            // Cut paper
            result = JPOS_CutPaper(_printerHandle, 100);
            if (result != 0)
            {
                Console.WriteLine($"Warning: Failed to cut paper: {result}");
            }

            Console.WriteLine("Receipt printed successfully using JavaPOS!");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"JavaPOS printing failed: {ex.Message}", ex);
        }
        finally
        {
            if (_isOpen && _printerHandle != IntPtr.Zero)
            {
                JPOS_Release(_printerHandle);
                JPOS_Close(_printerHandle);
                _isOpen = false;
            }
        }
    }

    private string FindEpsonPrinter()
    {
        // JavaPOS logical names are typically configured in jpos.xml
        // Common EPSON printer logical names
        var possibleNames = new[]
        {
            "EpsonTM-T20III",
            "EpsonTM-T20",
            "EPSON_TM-T20III",
            "EPSON_TM-T20",
            "TM-T20III",
            "TM-T20",
            "EpsonPrinter",
            "EPSON_Printer"
        };

        foreach (var name in possibleNames)
        {
            try
            {
                int result = JPOS_Open(name, out IntPtr testHandle);
                if (result == 0)
                {
                    JPOS_Close(testHandle);
                    return name;
                }
            }
            catch
            {
                // Continue to next name
            }
        }

        return string.Empty;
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

    public static List<string> GetAvailableJavaPosPrinters()
    {
        var printers = new List<string>();
        
        // Common JavaPOS logical names for EPSON printers
        var possibleNames = new[]
        {
            "EpsonTM-T20III",
            "EpsonTM-T20",
            "EPSON_TM-T20III",
            "EPSON_TM-T20",
            "TM-T20III",
            "TM-T20",
            "EpsonPrinter",
            "EPSON_Printer"
        };

        foreach (var name in possibleNames)
        {
            try
            {
                int result = JPOS_Open(name, out IntPtr testHandle);
                if (result == 0)
                {
                    printers.Add(name);
                    JPOS_Close(testHandle);
                }
            }
            catch
            {
                // Continue to next name
            }
        }

        return printers;
    }
}
