using PrintingEpson.Services;

namespace PrintingEpson;

public class JavaPosTester
{
    public static void TestJavaPos()
    {
        Console.WriteLine("JavaPOS Testing Utility");
        Console.WriteLine("=======================");
        
        // Check JavaPOS installation
        JavaPosConfigHelper.ShowJavaPosInfo();
        
        // Check configuration
        JavaPosConfigHelper.CreateJavaPosConfig();
        
        // Test available printers
        Console.WriteLine("\nTesting JavaPOS Printers:");
        Console.WriteLine("=========================");
        
        var javaPosPrinters = JavaPosService.GetAvailableJavaPosPrinters();
        if (javaPosPrinters.Count > 0)
        {
            Console.WriteLine($"Found {javaPosPrinters.Count} JavaPOS printers:");
            foreach (var printer in javaPosPrinters)
            {
                Console.WriteLine($"  ✓ {printer}");
            }
        }
        else
        {
            Console.WriteLine("No JavaPOS printers found.");
            Console.WriteLine("\nPossible solutions:");
            Console.WriteLine("1. Install EPSON JavaPOS drivers");
            Console.WriteLine("2. Configure jpos.xml with printer settings");
            Console.WriteLine("3. Check JavaPOS ADK installation");
        }
        
        // Test printing if printers are available
        if (javaPosPrinters.Count > 0)
        {
            Console.WriteLine("\nTesting JavaPOS printing...");
            TestJavaPosPrinting();
        }
    }
    
    private static void TestJavaPosPrinting()
    {
        try
        {
            var printerService = new JavaPosService();
            var templateService = new ReceiptTemplateService();
            
            Console.WriteLine("Creating test receipt...");
            var testReceipt = templateService.CreateSampleReceipt();
            
            Console.WriteLine("Attempting to print test receipt...");
            printerService.PrintReceiptAsync(testReceipt).Wait();
            
            Console.WriteLine("✓ JavaPOS printing test successful!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ JavaPOS printing test failed: {ex.Message}");
            Console.WriteLine("\nTroubleshooting:");
            Console.WriteLine("1. Check JavaPOS DLL is accessible");
            Console.WriteLine("2. Verify printer is connected and powered on");
            Console.WriteLine("3. Check jpos.xml configuration");
            Console.WriteLine("4. Ensure EPSON JavaPOS drivers are installed");
        }
    }
}
