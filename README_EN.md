[中文](README.md)

# TapTunHelperCsharp

[![NuGet Version](https://img.shields.io/nuget/v/TapTunHelperCsharp.svg)](https://www.nuget.org/packages/TapTunHelperCsharp/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/TapTunHelperCsharp.svg)](https://www.nuget.org/packages/TapTunHelperCsharp/)
[![License](https://img.shields.io/badge/License-Apache_2.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)

## Introduction

This project provides a cross-platform .NET wrapper for the [taptun-helper](https://github.com/5656565566/taptun-helper) C library, enabling you to easily create and manage TUN/TAP virtual network devices in C#.

It abstracts the underlying C function calls into simple and easy-to-use C# classes, and automatically handles cross-platform (Windows and Linux) dynamic link library loading.

## Features

- **Cross-Platform**: Provides a unified API on both Windows and Linux.
- **Easy to Use**: Manage the complete device lifecycle through the `TapTun` class.
- **Object-Oriented**: Encapsulates device handles and states within objects, ensuring proper resource release via the `IDisposable` pattern.
- **Full-Featured**: Supports device activation, setting IPv4/IPv6 addresses, obtaining MAC addresses, and reading/writing network packets.

## Getting Started

### Installation

You can install `TapTunHelperCsharp` via the NuGet Package Manager.

**Package Manager (Visual Studio):**
```powershell
NuGet\Install-Package TapTunHelperCsharp
```

### Example

```csharp
using TapTunHelperCsharp;
using System;
using System.Text;

using var tapTun = new TapTun("xxx");

Console.WriteLine($"[INFO] Device opened: {tapTun.DeviceInfo.IfName}");

// Activate the device
if (!tapTun.Activate())
{
    Console.WriteLine("[ERROR] Failed to activate device.");
    return;
}
Console.WriteLine("[INFO] Device activated.");

// Set IP address
if (!tapTun.SetIPAddress("10.0.8.1", "255.255.255.0"))
{
    Console.WriteLine("[ERROR] Failed to set IP address.");
    return;
}
Console.WriteLine("[INFO] IP address set to 10.0.8.1");

// Get MAC address
var macAddress = tapTun.GetMacAddress();
if (macAddress != null)
{
    Console.WriteLine($"[INFO] MAC Address: {BitConverter.ToString(macAddress)}");
}

// Loop to read packets
Console.WriteLine("[INFO] Waiting for incoming packets...");
var buffer = new byte;
while (true)
{
    try
    {
        int bytesRead = tapTun.Read(buffer);
        if (bytesRead > 0)
        {
            Console.WriteLine($"[DATA] Received {bytesRead} bytes.");
            // Process your packets here...
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR] An error occurred while reading: {ex.Message}");
        break;
    }
}
```