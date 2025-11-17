using System.IO.Ports;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using PrintingEpson.Models;

namespace PrintingEpson.Services;

public class EpsonPrinterService
{
    private string _portName;
    private readonly int _baudRate;
    private readonly Parity _parity;
    private readonly int _dataBits;
    private readonly StopBits _stopBits;

    public EpsonPrinterService(string portName = "COM1", int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
    {
        _portName = portName;
        _baudRate = baudRate;
        _parity = parity;
        _dataBits = dataBits;
        _stopBits = stopBits;
    }

    public async Task PrintReceiptAsync(Receipt receipt)
    {
        _portName = File.ReadAllText("port.txt");
        using var serialPort = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits);
        
        try
        {
            serialPort.Open();
            var receiptData = GenerateReceiptData(receipt);
            var bytes = Encoding.UTF8.GetBytes(receiptData);
            
            await serialPort.BaseStream.WriteAsync(bytes, 0, bytes.Length);
            await serialPort.BaseStream.FlushAsync();
            
            // Wait a bit for the print job to complete
            await Task.Delay(1000);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to print receipt: {ex.Message}", ex);
        }
        finally
        {
            if (serialPort.IsOpen)
                serialPort.Close();
        }
    }

    private string GenerateReceiptData(Receipt receipt)
    {
        var sb = new StringBuilder();
        
        // Initialize printer
        sb.Append(ESC + "@"); // Initialize printer
        
        // Print organization logo if available
        if (!string.IsNullOrEmpty(receipt.LogoPath))
        {
            string pathImg = "logo.png";
            // Try multiple possible paths for the logo
            string[] possiblePaths = {
                pathImg,
                receipt.LogoPath,
                Path.Combine(Directory.GetCurrentDirectory(), receipt.LogoPath),
                Path.Combine("PrintingEpson", receipt.LogoPath),
                Path.Combine(Directory.GetCurrentDirectory(), "PrintingEpson", receipt.LogoPath)
            };
            
            string? validLogoPath = null;
            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    validLogoPath = path;
                    break;
                }
            }
            
            if (validLogoPath != null)
            {
                Console.WriteLine($"Loading logo from: {validLogoPath}");
                sb.Append(GenerateLogoCommands(validLogoPath));
            }
            else
            {
                Console.WriteLine($"Warning: Logo file not found. Tried paths:");
                foreach (var path in possiblePaths)
                {
                    Console.WriteLine($"  - {path}");
                }
                Console.WriteLine($"Current working directory: {Directory.GetCurrentDirectory()}");
            }
        }
        
        // Organization header - Restaurant name in bold and centered
        sb.Append(ESC + "a" + (char)1); // Center alignment
        sb.Append(ESC + "!" + (char)0x18); // Double height and width
        sb.Append(receipt.OrganisationName + "\n");
        sb.Append("\n");

        // Address and contact info
        sb.Append(ESC + "!" + (char)0x00); // Normal text
        sb.Append(ESC + "a" + (char)0); // Left alignment
        sb.Append(receipt.Adresse1 + "\n");
        sb.Append(receipt.Adresse2 + "\n");
        sb.Append("\n");

        // Business identification numbers
        if (!string.IsNullOrEmpty(receipt.RCCM))
            sb.Append($"{receipt.RCCM}\n");
        if (!string.IsNullOrEmpty(receipt.IdOrganisation))
            sb.Append($"{receipt.IdOrganisation}\n");
        if (!string.IsNullOrEmpty(receipt.NumeroImpot))
            sb.Append($"{receipt.NumeroImpot}\n");
        sb.Append("\n");

        // Contact phone numbers
        if (!string.IsNullOrEmpty(receipt.Phone1))
            sb.Append($"CALL SERVICE {receipt.Phone1}\n");
        if (!string.IsNullOrEmpty(receipt.Phone2))
            sb.Append($"CALL SERVICE {receipt.Phone2}\n");
        sb.Append($"PAYEMENT mpesa: 08000436514\n");

        // Separator line
        sb.Append(new string('-', 32) + "\n");
        
        // Table and transaction info - formatted like the receipt
        sb.Append($"table : {receipt.TableName}\n");
        
        // Date and time info on the right side
        sb.Append($"Date : {receipt.Date:dd.MM.yyyy}\n");
        sb.Append($"Time : {receipt.Time:HH:mm}\n");
        
        // Separator line
        sb.Append(new string('-', 32) + "\n");
        
        // Items header
        sb.Append("Description".PadRight(15) + "Price".PadRight(8) + "Amt".PadRight(5) + "Total\n");
        sb.Append(new string('-', 32) + "\n");
        
        // Items
        foreach (var item in receipt.Items)
        {
            sb.Append(item.ProductName.PadRight(15) + 
                     item.Price.ToString("N0").PadRight(8) + 
                     item.Qte.ToString().PadRight(5) + 
                     item.Total.ToString("N2") + "\n");
        }
        
        // Double separator line
        sb.Append(new string('=', 32) + "\n");
        
        // Totals section
        sb.Append($"TOTAL TL (Fc) : {receipt.Total}\n");
        sb.Append($"TOTAL TL ($) : {receipt.NetTotal:N2}\n");
        
        // Cut paper
        sb.Append(ESC + "d" + (char)3); // Feed 3 lines
        sb.Append(ESC + "m"); // Cut paper
        
        return sb.ToString();
    }

    private string GenerateLogoCommands(string logoPath)
    {
        try
        {
            Console.WriteLine($"Attempting to load logo from: {logoPath}");
            
            // Load and resize the image
            using var originalImage = new Bitmap(logoPath);
            Console.WriteLine($"Logo loaded successfully. Original size: {originalImage.Width}x{originalImage.Height}");
            
            var resizedImage = ResizeImageForPrinter(originalImage, 384); // 384 dots width for 80mm paper
            Console.WriteLine($"Logo resized to: {resizedImage.Width}x{resizedImage.Height}");
            
            // Convert to bitmap data for ESC/POS
            var bitmapData = ConvertImageToBitmapData(resizedImage);
            Console.WriteLine($"Bitmap data converted. Size: {bitmapData.GetLength(0)}x{bitmapData.GetLength(1)}");
            
            var sb = new StringBuilder();
            
            // Center the logo
            sb.Append(ESC + "a" + (char)1); // Center alignment
            
            // Print the logo using ESC/POS bitmap commands
            sb.Append(ESC + "3" + (char)24); // Set line spacing to 24/180 inch
            
            // Print bitmap in chunks (ESC/POS limitation)
            for (int y = 0; y < bitmapData.GetLength(0); y += 24)
            {
                var chunkHeight = Math.Min(24, bitmapData.GetLength(0) - y);
                var chunkData = ExtractBitmapChunk(bitmapData, y, chunkHeight, resizedImage.Width);
                
                // ESC * m nL nH d1...dk (bitmap mode)
                // m=33 for 24-dot single density, nL and nH are width in bytes
                var widthInBytes = resizedImage.Width / 8;
                sb.Append(ESC + "*" + (char)33); // 24-dot single density
                sb.Append((char)(widthInBytes & 0xFF)); // nL (width in bytes)
                sb.Append((char)((widthInBytes >> 8) & 0xFF)); // nH (width in bytes)
                sb.Append(chunkData);
                sb.Append("\n");
            }
            
            // Reset line spacing
            sb.Append(ESC + "2"); // Reset line spacing
            sb.Append("\n");
            
            Console.WriteLine("Logo commands generated successfully");
            return sb.ToString();
        }
        catch (Exception ex)
        {
            // If logo printing fails, just continue without it
            Console.WriteLine($"Error: Could not print logo: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return "";
        }
    }
    
    private Bitmap ResizeImageForPrinter(Bitmap originalImage, int maxWidth)
    {
        var ratio = (double)maxWidth / originalImage.Width;
        var newHeight = (int)(originalImage.Height * ratio);
        
        var resizedImage = new Bitmap(maxWidth, newHeight);
        using (var graphics = Graphics.FromImage(resizedImage))
        {
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(originalImage, 0, 0, maxWidth, newHeight);
        }
        
        return resizedImage;
    }
    
    private bool[,] ConvertImageToBitmapData(Bitmap image)
    {
        var bitmapData = new bool[image.Height, image.Width];
        
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                var pixel = image.GetPixel(x, y);
                // Convert to grayscale and determine if pixel should be black
                var grayValue = (int)(pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114);
                bitmapData[y, x] = grayValue < 128; // Threshold for black/white
            }
        }
        
        return bitmapData;
    }
    
    private byte[] ExtractBitmapChunk(bool[,] bitmapData, int startY, int height, int width)
    {
        var bytes = new List<byte>();
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x += 8)
            {
                byte b = 0;
                for (int bit = 0; bit < 8; bit++)
                {
                    if (x + bit < width && startY + y < bitmapData.GetLength(0))
                    {
                        if (bitmapData[startY + y, x + bit])
                        {
                            b |= (byte)(0x80 >> bit);
                        }
                    }
                }
                bytes.Add(b);
            }
        }
        
        return bytes.ToArray();
    }

    // ESC/POS command constants
    private const char ESC = '\x1B';
    
    public static List<string> GetAvailablePorts()
    {
        return SerialPort.GetPortNames().ToList();
    }
    
    public static bool TestPortConnection(string portName, int baudRate = 9600)
    {
        try
        {
            using var port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            port.ReadTimeout = 2000;
            port.WriteTimeout = 2000;
            
            port.Open();
            
            // Send ESC/POS initialization command
            var initCommand = new byte[] { 0x1B, 0x40 }; // ESC @
            port.Write(initCommand, 0, initCommand.Length);
            
            // Wait for response
            Thread.Sleep(500);
            
            // Check if we get any response
            bool hasResponse = port.BytesToRead > 0;
            
            port.Close();
            return hasResponse;
        }
        catch
        {
            return false;
        }
    }
}
