using PrintingEpson.Models;
using PrintingEpson.Services;
using System.Runtime.InteropServices;

namespace PrintingEpson;

class Program
{
    private static IHttpListenerService? httpListenerService;
    private static UnifiedPrinterService? printerService;
    private static ReceiptTemplateService? templateService;
    private static ReceiptSettings? receiptSettings;
    private static bool hideConsole = false;
    
    // Windows API declarations for console hiding
    [DllImport("kernel32.dll")]
    private static extern IntPtr GetConsoleWindow();
    
    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;

    static async Task Main(string[] args)
    {
        // Check for console hiding mode
        hideConsole = args.Contains("-m") ? false : true;
        
        // Hide console window if -m flag is specified
        if (hideConsole)
        {
            var consoleWindow = GetConsoleWindow();
            ShowWindow(consoleWindow, SW_HIDE);
        }
        
        if (!hideConsole)
        {
            Console.WriteLine("Epson TM-T20III Receipt Printer - Direct Print Mode");
            Console.WriteLine("==================================================");
        }

        // Check for HTTP-only mode
        bool httpOnlyMode = (args.Contains("--test") || args.Contains("-t")) ? false : true;
        
        // Load configuration
        var configService = new ConfigurationService();
        var printerSettings = configService.GetPrinterSettings();
        receiptSettings = configService.GetReceiptSettings();
        
        // Initialize HTTP Listener Service (but don't start it yet)
        httpListenerService = new HttpListenerService();
        httpListenerService.CommandReceived += OnCommandReceived;
        httpListenerService.PrintRequestReceived += OnPrintRequestReceived;
        
        // Check JavaPOS installation first
        if (!hideConsole)
        {
            Console.WriteLine("\nChecking JavaPOS installation...");
        }
        JavaPosConfigHelper.ShowJavaPosInfo();
        
        // Display available printers
        var availablePrinters = UnifiedPrinterService.GetAvailablePrinters();
        if (!hideConsole)
        {
            Console.WriteLine("\nAvailable Printers:");
        }
        if (availablePrinters.Count == 0)
        {
            if (!hideConsole)
            {
                Console.WriteLine("No printers found. Please connect your Epson printer and try again.");
                Console.WriteLine("\nTroubleshooting:");
                Console.WriteLine("1. Ensure JavaPOS ADK is installed");
                Console.WriteLine("2. Install EPSON JavaPOS drivers");
                Console.WriteLine("3. Check jpos.xml configuration");
            }
            return;
        }
        
        if (!hideConsole)
        {
            for (int i = 0; i < availablePrinters.Count; i++)
            {
                var printer = availablePrinters[i];
                Console.WriteLine($"{i + 1}. {printer.Name} ({printer.Description})");
            }
        }
        
        PrinterInfo selectedPrinter;
        
        if (httpOnlyMode || hideConsole)
        {
            // HTTP-only mode or hidden console: automatically select COM1 or first available printer
            if (!hideConsole)
            {
                Console.WriteLine("\nHTTP-only mode: Auto-selecting printer...");
            }
            selectedPrinter = availablePrinters.FirstOrDefault(p => p.Name.Contains("COM1")) 
                ?? availablePrinters.FirstOrDefault(p => p.ConnectionType == PrinterConnectionType.Serial)
                ?? availablePrinters.First();
        }
        else
        {
            // Interactive mode: get printer selection from user
            Console.Write($"\nSelect printer (1-{availablePrinters.Count}, or press Enter for default COM1): ");
            var selection = Console.ReadLine();
            
            if (string.IsNullOrEmpty(selection))
            {
                // Use COM1 as default, or first available printer
                selectedPrinter = availablePrinters.FirstOrDefault(p => p.Name.Contains("COM1")) 
                    ?? availablePrinters.FirstOrDefault(p => p.ConnectionType == PrinterConnectionType.Serial)
                    ?? availablePrinters.First();
            }
            else
            {
                if (int.TryParse(selection, out int index) && index > 0 && index <= availablePrinters.Count)
                {
                    selectedPrinter = availablePrinters[index - 1];
                }
                else
                {
                    Console.WriteLine("Invalid selection. Using default COM1 or first available printer.");
                    selectedPrinter = availablePrinters.FirstOrDefault(p => p.Name.Contains("COM1")) 
                        ?? availablePrinters.First();
                }
            }
        }
        
        if (!hideConsole)
        {
            Console.WriteLine($"Selected: {selectedPrinter.Name} ({selectedPrinter.Description})");
        }
        
        // Create services
        printerService = new UnifiedPrinterService(selectedPrinter.ConnectionType, selectedPrinter.Name);
        templateService = new ReceiptTemplateService();
        
        // Now that services are initialized, start HTTP Listener
        var httpTask = Task.Run(async () =>
        {
            await httpListenerService.StartHttpListenerAsync("http://localhost:8080/");
        });
        
        if (!hideConsole)
        {
            Console.WriteLine("\nHTTP Listener started on http://localhost:8080/");
            Console.WriteLine("Send commands via:");
            Console.WriteLine("  GET: http://localhost:8080/?command=yourcommand");
            Console.WriteLine("  POST: http://localhost:8080/ (with command in body)");
        }
        
        try
        {
            if (!httpOnlyMode && !hideConsole)
            {
                // Create and print sample receipt (only in interactive mode)
                Console.WriteLine("\nCreating sample receipt...");
                var sampleReceipt = templateService.CreateSampleReceipt();
                
                // Override with configuration settings
                sampleReceipt.OrganisationName = receiptSettings!.StoreName;
                sampleReceipt.Adresse1 = receiptSettings.StoreAddress;
                sampleReceipt.Phone1 = receiptSettings.StorePhone;
                sampleReceipt.ThanksMessage = receiptSettings.FooterMessage;
                
                Console.WriteLine("Sample Receipt Details:");
                Console.WriteLine($"Organization: {sampleReceipt.OrganisationName}");
                Console.WriteLine($"Table: {sampleReceipt.TableName}");
                Console.WriteLine($"Total: {sampleReceipt.Total:C}");
                Console.WriteLine($"Items: {sampleReceipt.Items.Count}");
                
                Console.WriteLine("\nPrinting receipt...");
                await printerService.PrintReceiptAsync(sampleReceipt);
                Console.WriteLine("Receipt printed successfully!");
                
                // Interactive mode
                Console.WriteLine("\n=== Interactive Mode ===");
                Console.WriteLine("Enter 'q' to quit, or press Enter to print another sample receipt");
            }
            else if (hideConsole)
            {
                // Hidden console mode: just wait for HTTP requests
                // No console output needed
            }
            else
            {
                // HTTP-only mode: just wait for HTTP requests
                Console.WriteLine("\n=== HTTP-Only Mode ===");
                Console.WriteLine("Waiting for HTTP print requests...");
                Console.WriteLine("Press Ctrl+C to exit");
            }
            
            while (true)
            {
                if (httpOnlyMode || hideConsole)
                {
                    // HTTP-only mode or hidden console: just wait indefinitely for HTTP requests
                    await Task.Delay(1000);
                }
                else
                {
                    // Interactive mode: wait for user input
                    var input = Console.ReadLine();
                    if (input?.ToLower() == "q")
                        break;
                    
                    Console.WriteLine("Printing another sample receipt...");
                    var newReceipt = templateService.CreateSampleReceipt();
                    
                    // Override with configuration settings
                    newReceipt.OrganisationName = receiptSettings!.StoreName;
                    newReceipt.Adresse1 = receiptSettings.StoreAddress;
                    newReceipt.Phone1 = receiptSettings.StorePhone;
                    newReceipt.ThanksMessage = receiptSettings.FooterMessage;
                    
                    await printerService.PrintReceiptAsync(newReceipt);
                    Console.WriteLine("Receipt printed! Press Enter for another or 'q' to quit.");
                }
            }
        }
        catch (Exception ex)
        {
            if (!hideConsole)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("\nTroubleshooting tips:");
                Console.WriteLine("1. Make sure the printer is connected and powered on");
                Console.WriteLine("2. Verify the COM port is correct");
                Console.WriteLine("3. Check that the printer driver is installed");
                Console.WriteLine("4. Try a different COM port");
                
                // Additional troubleshooting for COM port issues
                if (selectedPrinter.ConnectionType == PrinterConnectionType.Serial)
                {
                    Console.WriteLine("\n=== COM Port Specific Troubleshooting ===");
                    Console.WriteLine("Your EPSON TM-T20III might not appear as a COM port when connected via USB.");
                    Console.WriteLine("Try these solutions:");
                    Console.WriteLine("1. Check Device Manager for 'EPSON TM-T20III' under 'Software devices'");
                    Console.WriteLine("2. If found there, the printer should be used as USB printer, not COM port");
                    Console.WriteLine("3. Install EPSON Advanced Printer Driver (APD) from EPSON website");
                    Console.WriteLine("4. The printer might need to be configured as Windows printer");
                    
                    Console.WriteLine("\nRun COM port test? (y/n): ");
                    var testInput = Console.ReadLine();
                    if (testInput?.ToLower() == "y")
                    {
                        ComPortTester.TestComPorts();
                        ComPortTester.CheckEpsonDevices();
                    }
                }
            }
        }
        
        if (!hideConsole)
        {
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        
        // Cleanup
        if (httpListenerService != null)
        {
            await httpListenerService.StopHttpListenerAsync();
        }
    }
    
    private static async void OnCommandReceived(object? sender, string command)
    {
        if (!hideConsole)
        {
            Console.WriteLine($"\n[HTTP] Command received: {command}");
        }
        
        if (printerService == null || templateService == null || receiptSettings == null)
        {
            if (!hideConsole)
            {
                Console.WriteLine("[HTTP] Services not initialized yet. Ignoring command.");
            }
            return;
        }
        
        try
        {
            switch (command.ToLower())
            {
                case "print":
                case "print_receipt":
                    if (!hideConsole)
                    {
                        Console.WriteLine("[HTTP] Printing sample receipt...");
                    }
                    var receipt = templateService.CreateSampleReceipt();
                    
                    // Override with configuration settings
                    receipt.OrganisationName = receiptSettings.StoreName;
                    receipt.Adresse1 = receiptSettings.StoreAddress;
                    receipt.Phone1 = receiptSettings.StorePhone;
                    receipt.ThanksMessage = receiptSettings.FooterMessage;
                    
                    await printerService.PrintReceiptAsync(receipt);
                    if (!hideConsole)
                    {
                        Console.WriteLine("[HTTP] Receipt printed successfully!");
                    }
                    break;
                    
                case "status":
                    if (!hideConsole)
                    {
                        Console.WriteLine("[HTTP] Printer status: Available");
                    }
                    break;
                    
                case "help":
                    if (!hideConsole)
                    {
                        Console.WriteLine("[HTTP] Available commands:");
                        Console.WriteLine("  - print / print_receipt: Print a sample receipt");
                        Console.WriteLine("  - status: Check printer status");
                        Console.WriteLine("  - help: Show this help message");
                    }
                    break;
                    
                default:
                    if (!hideConsole)
                    {
                        Console.WriteLine($"[HTTP] Unknown command: {command}. Type 'help' for available commands.");
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            if (!hideConsole)
            {
                Console.WriteLine($"[HTTP] Error processing command '{command}': {ex.Message}");
            }
        }
    }
    
    private static async void OnPrintRequestReceived(object? sender, PrintRequest printRequest)
    {
        if (!hideConsole)
        {
            Console.WriteLine($"\n[HTTP] Print request received with receipt data");
        }
        
        if (printerService == null || templateService == null || receiptSettings == null)
        {
            if (!hideConsole)
            {
                Console.WriteLine("[HTTP] Services not initialized yet. Ignoring print request.");
            }
            return;
        }
        
        try
        {
            if (printRequest.Receipt == null)
            {
                if (!hideConsole)
                {
                    Console.WriteLine("[HTTP] No receipt data provided in print request.");
                }
                return;
            }
            
            if (!hideConsole)
            {
                Console.WriteLine("[HTTP] Creating receipt from provided data...");
            }
            
            // Create receipt from the provided data
            var receipt = new Receipt
            {
                OrganisationName = !string.IsNullOrEmpty(printRequest.Receipt.OrganisationName) 
                    ? printRequest.Receipt.OrganisationName 
                    : receiptSettings.StoreName,
                Adresse1 = !string.IsNullOrEmpty(printRequest.Receipt.Adresse1) 
                    ? printRequest.Receipt.Adresse1 
                    : receiptSettings.StoreAddress,
                Adresse2 = printRequest.Receipt.Adresse2,
                Phone1 = !string.IsNullOrEmpty(printRequest.Receipt.Phone1) 
                    ? printRequest.Receipt.Phone1 
                    : receiptSettings.StorePhone,
                Phone2 = printRequest.Receipt.Phone2,
                RCCM = printRequest.Receipt.RCCM,
                IdOrganisation = printRequest.Receipt.IdOrganisation,
                NumeroImpot = printRequest.Receipt.NumeroImpot,
                LogoPath = printRequest.Receipt.LogoPath,
                TableName = printRequest.Receipt.TableName,
                Date = printRequest.Receipt.Date,
                Time = printRequest.Receipt.Time,
                ThanksMessage = !string.IsNullOrEmpty(printRequest.Receipt.ThanksMessage) 
                    ? printRequest.Receipt.ThanksMessage 
                    : receiptSettings.FooterMessage,
                Items = new List<ReceiptItem>(),
                Total = printRequest.Receipt.Total,
                NetTotal = printRequest.Receipt.NetTotal
            };
            
            // Convert receipt items
            foreach (var itemData in printRequest.Receipt.Items)
            {
                var receiptItem = new ReceiptItem
                {
                    ProductName = itemData.ProductName,
                    Qte = itemData.Qte,
                    Price = itemData.Price
                };
                receipt.Items.Add(receiptItem);
            }
            
            if (!hideConsole)
            {
                Console.WriteLine($"[HTTP] Receipt Details:");
                Console.WriteLine($"  Organization: {receipt.OrganisationName}");
                Console.WriteLine($"  Address 1: {receipt.Adresse1}");
                Console.WriteLine($"  Address 2: {receipt.Adresse2}");
                Console.WriteLine($"  Phone 1: {receipt.Phone1}");
                Console.WriteLine($"  Phone 2: {receipt.Phone2}");
                Console.WriteLine($"  RCCM: {receipt.RCCM}");
                Console.WriteLine($"  ID Organisation: {receipt.IdOrganisation}");
                Console.WriteLine($"  Numero Impot: {receipt.NumeroImpot}");
                Console.WriteLine($"  Table: {receipt.TableName}");
                Console.WriteLine($"  Date: {receipt.Date:dd/MM/yyyy} {receipt.Time:HH:mm}");
                Console.WriteLine($"  Items: {receipt.Items.Count}");
                Console.WriteLine($"  Total: {receipt.Total:C}");
                Console.WriteLine($"  Net Total: {receipt.NetTotal:C}");
            }
            
            if (!hideConsole)
            {
                Console.WriteLine("[HTTP] Printing receipt...");
            }
            await printerService.PrintReceiptAsync(receipt);
            if (!hideConsole)
            {
                Console.WriteLine("[HTTP] Receipt printed successfully!");
            }
        }
        catch (Exception ex)
        {
            if (!hideConsole)
            {
                Console.WriteLine($"[HTTP] Error processing print request: {ex.Message}");
            }
        }
    }
}
