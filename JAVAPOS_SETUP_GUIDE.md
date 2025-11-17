# JavaPOS Setup Guide for EPSON TM-T20III

## Overview
JavaPOS (Java Point of Sale) is the recommended way to communicate with EPSON TM-T20III printers. This guide will help you set up JavaPOS with your EPSON printer.

## Prerequisites
- JavaPOS ADK for Windows v1.14.37 (already installed)
- EPSON TM-T20III printer connected via USB
- EPSON JavaPOS drivers

## Step 1: Verify JavaPOS Installation

### Check Installation
```bash
# Run the JavaPOS test
dotnet run -- JavaPosTester
```

### Manual Check
1. Open File Explorer
2. Navigate to `C:\Program Files\JavaPOS\`
3. Look for `jpos.dll` file
4. Check for `jpos.xml` configuration file

## Step 2: Install EPSON JavaPOS Drivers

### Download EPSON JavaPOS Drivers
1. Go to EPSON website
2. Search for "EPSON JavaPOS drivers" or "EPSON TM-T20III JavaPOS"
3. Download the JavaPOS driver package
4. Install the drivers

### Verify Driver Installation
- Check `C:\Program Files\JavaPOS\drivers\` for EPSON drivers
- Look for EPSON-specific JavaPOS libraries

## Step 3: Configure jpos.xml

### Find jpos.xml
The configuration file is typically located at:
- `C:\Program Files\JavaPOS\jpos.xml`
- `C:\jpos\jpos.xml`
- `C:\ProgramData\JavaPOS\jpos.xml`

### Sample Configuration
```xml
<?xml version="1.0" encoding="UTF-8"?>
<jpos>
    <logicalName>EpsonTM-T20III</logicalName>
    <serviceClass>com.epson.eposprint.EposPrinter</serviceClass>
    <property name="port" value="USB"/>
    <property name="model" value="TM-T20III"/>
    <property name="timeout" value="10000"/>
    <property name="usbVendorId" value="0x04B8"/>
    <property name="usbProductId" value="0x0202"/>
</jpos>
```

### Common Logical Names
- `EpsonTM-T20III`
- `EpsonTM-T20`
- `EPSON_TM-T20III`
- `EPSON_TM-T20`
- `TM-T20III`
- `TM-T20`

## Step 4: Test JavaPOS Connection

### Run the Test
```bash
# Test JavaPOS setup
dotnet run -- JavaPosTester

# Or use the batch file
test_javapos.bat
```

### Expected Output
```
✓ JavaPOS DLL found: C:\Program Files\JavaPOS\jpos.dll
✓ EPSON JavaPOS drivers found: C:\Program Files\JavaPOS\drivers\epson
Found 1 JavaPOS printers:
  ✓ EpsonTM-T20III
✓ JavaPOS printing test successful!
```

## Step 5: Use JavaPOS in Application

### Run the Application
```bash
dotnet run
```

### Select JavaPOS Printer
1. When the application shows available printers
2. Look for "JavaPOS Printer (Recommended)" options
3. Select the JavaPOS printer
4. The application will use JavaPOS for printing

## Troubleshooting

### Issue 1: "JavaPOS DLL not found"
**Solution:**
1. Reinstall JavaPOS ADK
2. Check installation path
3. Verify DLL file exists

### Issue 2: "No JavaPOS printers found"
**Solution:**
1. Install EPSON JavaPOS drivers
2. Configure jpos.xml properly
3. Check logical name in configuration

### Issue 3: "Failed to open JavaPOS printer"
**Solution:**
1. Check printer is connected and powered on
2. Verify logical name in jpos.xml
3. Check USB connection
4. Restart JavaPOS service

### Issue 4: "Access denied to printer"
**Solution:**
1. Run application as Administrator
2. Check printer permissions
3. Verify printer is not in use by another application

## Configuration Examples

### USB Connection
```xml
<jpos>
    <logicalName>EpsonTM-T20III</logicalName>
    <serviceClass>com.epson.eposprint.EposPrinter</serviceClass>
    <property name="port" value="USB"/>
    <property name="model" value="TM-T20III"/>
</jpos>
```

### Network Connection
```xml
<jpos>
    <logicalName>EpsonTM-T20III</logicalName>
    <serviceClass>com.epson.eposprint.EposPrinter</serviceClass>
    <property name="port" value="TCP/IP"/>
    <property name="ipAddress" value="192.168.1.100"/>
    <property name="model" value="TM-T20III"/>
</jpos>
```

## Benefits of JavaPOS

1. **Standardized Interface** - Industry standard for POS devices
2. **Better Integration** - Designed specifically for EPSON printers
3. **Reliable Communication** - More stable than direct COM port access
4. **Feature Rich** - Access to all EPSON printer features
5. **Cross-Platform** - Works on different operating systems

## Next Steps

1. **Test the setup** using `test_javapos.bat`
2. **Run the application** and select JavaPOS printer
3. **Print a test receipt** to verify everything works
4. **Configure your application** to use JavaPOS by default

## Support

If you encounter issues:
1. Check the troubleshooting section above
2. Verify JavaPOS ADK installation
3. Ensure EPSON drivers are installed
4. Check jpos.xml configuration
5. Test with the provided utilities
