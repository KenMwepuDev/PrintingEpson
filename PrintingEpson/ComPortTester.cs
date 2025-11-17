using System.IO.Ports;
using PrintingEpson.Services;

namespace PrintingEpson;

public class ComPortTester
{
    public static void TestComPorts()
    {
        Console.WriteLine("COM Port Testing Utility");
        Console.WriteLine("========================");
        
        // Get all available COM ports
        var availablePorts = EpsonPrinterService.GetAvailablePorts();
        Console.WriteLine($"\nFound {availablePorts.Count} COM ports:");
        
        if (availablePorts.Count == 0)
        {
            Console.WriteLine("No COM ports found on this system.");
            Console.WriteLine("\nTroubleshooting:");
            Console.WriteLine("1. Check if your EPSON printer is connected via USB");
            Console.WriteLine("2. Check Device Manager for COM ports");
            Console.WriteLine("3. Install EPSON drivers if not already done");
            return;
        }
        
        foreach (var port in availablePorts)
        {
            Console.WriteLine($"  - {port}");
        }
        
        // Test each COM port
        Console.WriteLine("\nTesting COM ports for EPSON printer...");
        
        foreach (var portName in availablePorts)
        {
            Console.WriteLine($"\nTesting {portName}...");
            TestSinglePort(portName);
        }
        
        Console.WriteLine("\n=== Summary ===");
        Console.WriteLine("If no ports worked:");
        Console.WriteLine("1. Your EPSON printer might be connected as USB (not serial)");
        Console.WriteLine("2. Check Device Manager for 'EPSON TM-T20III' under 'Software devices'");
        Console.WriteLine("3. The printer might need to be configured as a Windows printer instead");
    }
    
    private static void TestSinglePort(string portName)
    {
        try
        {
            using var port = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One);
            port.ReadTimeout = 2000;
            port.WriteTimeout = 2000;
            
            Console.WriteLine($"  Attempting to open {portName}...");
            port.Open();
            Console.WriteLine($"  ✓ {portName} opened successfully");
            
            // Try to send ESC/POS initialization command
            Console.WriteLine($"  Sending ESC/POS initialization to {portName}...");
            var initCommand = new byte[] { 0x1B, 0x40 }; // ESC @
            port.Write(initCommand, 0, initCommand.Length);
            
            // Wait for response
            Thread.Sleep(500);
            
            if (port.BytesToRead > 0)
            {
                var response = new byte[port.BytesToRead];
                port.Read(response, 0, response.Length);
                Console.WriteLine($"  ✓ {portName} responded to ESC/POS commands (likely EPSON printer)");
                Console.WriteLine($"    Response: {BitConverter.ToString(response)}");
            }
            else
            {
                Console.WriteLine($"  - {portName} opened but no response to ESC/POS commands");
            }
            
            port.Close();
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"  ✗ {portName} is in use by another application");
        }
        catch (ArgumentException)
        {
            Console.WriteLine($"  ✗ {portName} is not a valid COM port");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  ✗ {portName} error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ✗ {portName} failed: {ex.Message}");
        }
    }
    
    public static void CheckEpsonDevices()
    {
        Console.WriteLine("\nChecking for EPSON devices in Windows...");
        Console.WriteLine("========================================");
        
        // Check Windows printers
        Console.WriteLine("\n1. Checking Windows Printers:");
        try
        {
            var printers = UsbPrinterService.GetEpsonPrinters();
            if (printers.Count > 0)
            {
                Console.WriteLine("Found EPSON printers:");
                foreach (var printer in printers)
                {
                    Console.WriteLine($"  ✓ {printer}");
                }
            }
            else
            {
                Console.WriteLine("No EPSON printers found in Windows");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking printers: {ex.Message}");
        }
        
        // Check Device Manager info
        Console.WriteLine("\n2. Device Manager Check:");
        Console.WriteLine("Please check Device Manager for:");
        Console.WriteLine("  - Look for 'EPSON TM-T20III' under 'Software devices'");
        Console.WriteLine("  - Look for 'EPSON' under 'Ports (COM & LPT)'");
        Console.WriteLine("  - Look for 'EPSON' under 'Universal Serial Bus devices'");
    }
}
