# COM Port Troubleshooting Guide for EPSON TM-T20III

## The Problem
When you select a COM port, it's not working. This is a common issue with EPSON TM-T20III printers connected via USB.

## Why This Happens
The EPSON TM-T20III when connected via USB often appears as a **software device** rather than a traditional COM port. This is because:

1. **USB Connection**: The printer uses USB communication, not serial
2. **Driver Behavior**: EPSON drivers create virtual devices, not COM ports
3. **Windows Recognition**: Windows sees it as "EPSON TM-T20III" in Device Manager under "Software devices"

## Solutions

### Solution 1: Use USB Printer Instead of COM Port

**Step 1: Check Device Manager**
1. Open Device Manager (Win + X, then Device Manager)
2. Look for "EPSON TM-T20III" under "Software devices"
3. If you see it there, the printer should be used as USB printer, not COM port

**Step 2: Install EPSON Driver**
1. Download EPSON Advanced Printer Driver (APD) from EPSON website
2. Install the driver
3. The printer should appear in "Devices and Printers" as "Epson TM-T20III Receipt"

**Step 3: Use USB Connection in Application**
- When the application shows available printers, select the USB printer option
- Don't select COM port options

### Solution 2: Force COM Port Creation (Advanced)

If you need COM port functionality:

**Step 1: Check for Virtual COM Ports**
1. In Device Manager, look under "Ports (COM & LPT)"
2. Look for any EPSON-related COM ports
3. If none exist, the printer doesn't support COM port mode

**Step 2: Install Virtual COM Port Driver**
1. Download EPSON Virtual COM Port driver
2. This creates a virtual COM port for the USB printer
3. The port will appear as COM3, COM4, etc.

### Solution 3: Test Current Setup

Run the COM port test to see what's available:

```bash
# Run the test
dotnet run -- ComPortTester
```

Or use the batch file:
```bash
test_com_ports.bat
```

## Common Issues and Fixes

### Issue 1: "No COM ports found"
**Cause**: EPSON printer connected via USB doesn't create COM ports
**Fix**: Use USB printer mode instead

### Issue 2: "COM port in use"
**Cause**: Another application is using the port
**Fix**: Close other applications, restart computer

### Issue 3: "COM port not responding"
**Cause**: Wrong port or printer not in serial mode
**Fix**: Check Device Manager, try different ports

### Issue 4: "Access denied to COM port"
**Cause**: Insufficient permissions or port locked
**Fix**: Run application as Administrator

## Testing Your Setup

### Test 1: Check Available Ports
```bash
dotnet run -- ComPortTester
```

### Test 2: Check Windows Printers
1. Open "Devices and Printers"
2. Look for "Epson TM-T20III Receipt"
3. If found, use USB mode in application

### Test 3: Check Device Manager
1. Open Device Manager
2. Look for EPSON devices in:
   - Software devices
   - Ports (COM & LPT)
   - Universal Serial Bus devices

## Recommended Approach

**For EPSON TM-T20III connected via USB:**

1. **Don't use COM ports** - Use USB printer mode
2. **Install EPSON driver** - Get it from EPSON website
3. **Use Windows printer** - Let Windows handle the communication
4. **Select USB printer** - In the application, choose the USB printer option

## Quick Fix

If you're having COM port issues:

1. **Stop trying to use COM ports**
2. **Install EPSON Advanced Printer Driver**
3. **Use the USB printer option in the application**
4. **The printer will work through Windows printer system**

## Still Having Issues?

Run this diagnostic:

```bash
# Test COM ports
dotnet run -- ComPortTester

# Check what the application sees
dotnet run
```

The application will show you all available printers and help you select the right one.
