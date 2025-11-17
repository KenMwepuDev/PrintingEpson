using PrintingEpson.Models;

namespace PrintingEpson.Services;

public class UnifiedPrinterService
{
    private readonly EpsonPrinterService? _serialPrinter;
    private readonly UsbPrinterService? _usbPrinter;
    private readonly JavaPosService? _javaPosPrinter;
    private readonly PrinterConnectionType _connectionType;

    public UnifiedPrinterService(PrinterConnectionType connectionType, string connectionString)
    {
        _connectionType = connectionType;
        
        switch (connectionType)
        {
            case PrinterConnectionType.Serial:
                _serialPrinter = new EpsonPrinterService(connectionString);
                break;
            case PrinterConnectionType.Usb:
                _usbPrinter = new UsbPrinterService(connectionString);
                break;
            case PrinterConnectionType.JavaPos:
                _javaPosPrinter = new JavaPosService();
                break;
            default:
                throw new ArgumentException("Invalid connection type", nameof(connectionType));
        }
    }

    public async Task PrintReceiptAsync(Receipt receipt)
    {
        switch (_connectionType)
        {
            case PrinterConnectionType.Serial:
                if (_serialPrinter != null)
                    await _serialPrinter.PrintReceiptAsync(receipt);
                break;
            case PrinterConnectionType.Usb:
                if (_usbPrinter != null)
                    await _usbPrinter.PrintReceiptAsync(receipt);
                break;
            case PrinterConnectionType.JavaPos:
                if (_javaPosPrinter != null)
                    await _javaPosPrinter.PrintReceiptAsync(receipt);
                break;
            default:
                throw new InvalidOperationException("Invalid connection type");
        }
    }

    public static List<PrinterInfo> GetAvailablePrinters()
    {
        var printers = new List<PrinterInfo>();
        
        // Get JavaPOS printers first (preferred for EPSON)
        var javaPosPrinters = JavaPosService.GetAvailableJavaPosPrinters();
        foreach (var printer in javaPosPrinters)
        {
            printers.Add(new PrinterInfo
            {
                Name = printer,
                ConnectionType = PrinterConnectionType.JavaPos,
                Description = "JavaPOS Printer (Recommended)"
            });
        }
        
        // Get USB printers
        var usbPrinters = UsbPrinterService.GetEpsonPrinters();
        foreach (var printer in usbPrinters)
        {
            printers.Add(new PrinterInfo
            {
                Name = printer,
                ConnectionType = PrinterConnectionType.Usb,
                Description = "USB Printer"
            });
        }
        
        // Get Serial ports
        var serialPorts = EpsonPrinterService.GetAvailablePorts();
        foreach (var port in serialPorts)
        {
            printers.Add(new PrinterInfo
            {
                Name = port,
                ConnectionType = PrinterConnectionType.Serial,
                Description = "Serial Port"
            });
        }
        
        return printers;
    }
}

public enum PrinterConnectionType
{
    Serial,
    Usb,
    JavaPos
}

public class PrinterInfo
{
    public string Name { get; set; } = string.Empty;
    public PrinterConnectionType ConnectionType { get; set; }
    public string Description { get; set; } = string.Empty;
}
