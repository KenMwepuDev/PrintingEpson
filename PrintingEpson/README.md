# Epson TM-T20III Receipt Printer Application

A C# console application for printing receipts using the Epson TM-T20III Series thermal printer via serial communication.

## Features

- **Dual Connection Support**: Both USB (Windows printer) and Serial (COM port) communication
- **ESC/POS Command Support**: Full support for Epson ESC/POS commands via serial
- **USB Printing**: Windows printer driver support for USB-connected printers
- **Receipt Templates**: Pre-built receipt templates with customizable formatting
- **Automatic Detection**: Automatically detects available printers and connection types
- **Interactive Mode**: User-friendly console interface
- **Error Handling**: Comprehensive error handling and troubleshooting tips

## Prerequisites

- .NET 9.0 or later
- Epson TM-T20III Series thermal printer
- USB-to-Serial adapter (if using USB connection)
- Windows with COM port support

## Setup Instructions

### 1. Hardware Setup

#### For USB Connection (Recommended):
1. Connect your Epson TM-T20III printer to your computer via USB cable
2. The printer will appear in Device Manager under "Software devices" as "EPSON TM-T20III"
3. No additional adapters needed

#### For Serial Connection:
1. Connect your Epson TM-T20III printer to your computer via serial cable
2. If using USB connection, ensure you have a USB-to-Serial adapter
3. Note the COM port assigned to your printer (e.g., COM1, COM2, etc.)

### 2. Software Setup

#### For USB Connection:
1. Install the Epson Advanced Printer Driver (APD) from Epson's website
2. The printer should appear in "Devices and Printers" as "Epson TM-T20III Receipt"
3. Configure printer settings:
   - Paper width: 80mm (standard for TM-T20III)
   - Print speed: 150mm/s (default)

#### For Serial Connection:
1. Install the Epson printer drivers for your operating system
2. Configure the printer settings:
   - Paper width: 80mm (standard for TM-T20III)
   - Print speed: 150mm/s (default)
   - Serial settings: 9600 baud, 8 data bits, 1 stop bit, no parity

### 3. Build and Run
```bash
dotnet build
dotnet run
```

## Usage

### Basic Usage
1. Run the application
2. The application will automatically detect available printers (both USB and Serial)
3. Select your Epson TM-T20III printer from the list
4. The application will print a sample receipt
5. Use interactive mode to print additional receipts

### Custom Receipts
```csharp
// Create a custom receipt
var items = new List<ReceiptItem>
{
    new ReceiptItem { Name = "Product 1", Quantity = 2, UnitPrice = 10.00m },
    new ReceiptItem { Name = "Product 2", Quantity = 1, UnitPrice = 15.50m }
};

var receipt = templateService.CreateCustomReceipt(
    "My Store",
    "123 Main St",
    "(555) 123-4567",
    "Cashier Name",
    items,
    0.08m, // 8% tax rate
    "Thank you for shopping with us!"
);

await printerService.PrintReceiptAsync(receipt);
```

## Configuration

### Serial Port Settings
The default settings are:
- Baud Rate: 9600
- Data Bits: 8
- Parity: None
- Stop Bits: One

You can modify these in the `EpsonPrinterService` constructor:

```csharp
var printerService = new EpsonPrinterService(
    portName: "COM1",
    baudRate: 9600,
    parity: Parity.None,
    dataBits: 8,
    stopBits: StopBits.One
);
```

### Receipt Formatting
The receipt includes:
- Store header (name, address, phone)
- Receipt number and date
- Cashier information
- Itemized list with quantities and prices
- Subtotal, tax, and total
- Payment information
- Footer message

## Troubleshooting

### Common Issues

1. **"No printers found"**
   - For USB: Check that the printer is connected and powered on, install Epson drivers
   - For Serial: Check that the printer is connected and powered on, verify USB-to-Serial adapter is working
   - Check Device Manager for device recognition

2. **"Failed to print receipt"**
   - For USB: Verify the correct printer is selected, check printer is online and has paper
   - For Serial: Verify the correct COM port is selected, try different baud rate settings
   - Ensure printer drivers are installed

3. **Printer not responding**
   - Check cable connections
   - For Serial: Verify printer is in ESC/POS mode, try different COM ports
   - For USB: Check Windows Device Manager for device conflicts
   - Restart the printer and try again

### ESC/POS Commands Used
- `ESC @` - Initialize printer
- `ESC a` - Alignment (left/center/right)
- `ESC !` - Character formatting (bold, double height/width)
- `ESC d` - Line feed
- `ESC m` - Cut paper

## File Structure

```
PrintingEpson/
├── Models/
│   ├── Receipt.cs          # Receipt data model
│   └── ReceiptItem.cs      # Receipt item data model
├── Services/
│   ├── EpsonPrinterService.cs    # Printer communication service
│   └── ReceiptTemplateService.cs # Receipt template service
├── Program.cs              # Main application entry point
└── README.md               # This file
```

## License

This project is provided as-is for educational and commercial use.
