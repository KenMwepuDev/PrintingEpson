using System.Xml;
using System.IO;

namespace PrintingEpson.Services;

public class JavaPosConfigHelper
{
    private const string JposConfigPath = @"C:\Program Files\JavaPOS\jpos.xml";
    private const string JposConfigPathAlt = @"C:\jpos\jpos.xml";
    
    public static void CreateJavaPosConfig()
    {
        try
        {
            Console.WriteLine("JavaPOS Configuration Helper");
            Console.WriteLine("============================");
            
            // Check if jpos.xml exists
            var configPath = FindJposConfig();
            if (string.IsNullOrEmpty(configPath))
            {
                Console.WriteLine("JavaPOS configuration not found. Creating sample configuration...");
                CreateSampleConfig();
            }
            else
            {
                Console.WriteLine($"Found JavaPOS config at: {configPath}");
                CheckEpsonConfiguration(configPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error with JavaPOS configuration: {ex.Message}");
        }
    }
    
    private static string FindJposConfig()
    {
        var possiblePaths = new[]
        {
            JposConfigPath,
            JposConfigPathAlt,
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "JavaPOS", "jpos.xml"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "JavaPOS", "jpos.xml"),
            @"C:\jpos\jpos.xml",
            @"C:\ProgramData\JavaPOS\jpos.xml"
        };
        
        foreach (var path in possiblePaths)
        {
            if (File.Exists(path))
            {
                return path;
            }
        }
        
        return string.Empty;
    }
    
    private static void CheckEpsonConfiguration(string configPath)
    {
        try
        {
            var doc = new XmlDocument();
            doc.Load(configPath);
            
            // Look for EPSON printer configuration
            var epsonNodes = doc.SelectNodes("//logicalName[contains(text(), 'Epson') or contains(text(), 'EPSON') or contains(text(), 'TM-T20')]");
            
            if (epsonNodes != null && epsonNodes.Count > 0)
            {
                Console.WriteLine("Found EPSON printer configurations:");
                foreach (XmlNode node in epsonNodes)
                {
                    Console.WriteLine($"  - {node.InnerText}");
                }
            }
            else
            {
                Console.WriteLine("No EPSON printer configurations found in jpos.xml");
                Console.WriteLine("You may need to add EPSON printer configuration manually.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading JavaPOS config: {ex.Message}");
        }
    }
    
    private static void CreateSampleConfig()
    {
        var sampleConfig = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<jpos>
    <logicalName>EpsonTM-T20III</logicalName>
    <serviceClass>com.epson.eposprint.EposPrinter</serviceClass>
    <property name=""port"" value=""USB""/>
    <property name=""model"" value=""TM-T20III""/>
    <property name=""timeout"" value=""10000""/>
</jpos>";

        try
        {
            var configDir = Path.GetDirectoryName(JposConfigPath);
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
            }
            
            File.WriteAllText(JposConfigPath, sampleConfig);
            Console.WriteLine($"Sample JavaPOS configuration created at: {JposConfigPath}");
            Console.WriteLine("You may need to modify this configuration for your specific setup.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to create sample config: {ex.Message}");
        }
    }
    
    public static void ShowJavaPosInfo()
    {
        Console.WriteLine("\nJavaPOS Information:");
        Console.WriteLine("===================");
        
        // Check JavaPOS installation
        var jposDllPath = @"C:\Program Files\JavaPOS\jpos.dll";
        if (File.Exists(jposDllPath))
        {
            Console.WriteLine($"✓ JavaPOS DLL found: {jposDllPath}");
        }
        else
        {
            Console.WriteLine("✗ JavaPOS DLL not found at expected location");
            Console.WriteLine("  Please ensure JavaPOS ADK is properly installed");
        }
        
        // Check for EPSON JavaPOS drivers
        var epsonDrivers = new[]
        {
            @"C:\Program Files\JavaPOS\drivers\epson",
            @"C:\Program Files\JavaPOS\drivers\EPSON",
            @"C:\Program Files\JavaPOS\drivers\epsonprint"
        };
        
        foreach (var driverPath in epsonDrivers)
        {
            if (Directory.Exists(driverPath))
            {
                Console.WriteLine($"✓ EPSON JavaPOS drivers found: {driverPath}");
                break;
            }
        }
        
        // Show configuration help
        Console.WriteLine("\nConfiguration Help:");
        Console.WriteLine("1. Ensure JavaPOS ADK is installed");
        Console.WriteLine("2. Install EPSON JavaPOS drivers");
        Console.WriteLine("3. Configure jpos.xml with your printer settings");
        Console.WriteLine("4. Use logical name in the application");
    }
}
