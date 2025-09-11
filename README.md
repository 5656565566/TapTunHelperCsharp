[English](https://github.com/5656565566/TapTunHelperCsharp/blob/main/README_EN.md)

# TapTunHelperCsharp

[![NuGet Version](https://img.shields.io/nuget/v/TapTunHelperCsharp.svg)](https://www.nuget.org/packages/TapTunHelperCsharp/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/TapTunHelperCsharp.svg)](https://www.nuget.org/packages/TapTunHelperCsharp/)
[![License](https://img.shields.io/badge/License-Apache_2.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)

## 介绍

本项目为 [taptun-helper](https://github.com/5656565566/taptun-helper) C 库提供了跨平台的 .NET 封装，允许你在 C# 中轻松地创建和管理 TUN/TAP 虚拟网络设备。

它将底层的 C 函数调用抽象为简单易用的 C# 类，并自动处理跨平台（Windows 和 Linux）的动态链接库加载。

## 特性

- **跨平台**：在 Windows 和 Linux 上提供统一的 API。
- **简单易用**：通过 `TapTun` 类管理设备的完整生命周期。
- **面向对象**：将设备句柄和状态封装在对象中，通过 `IDisposable` 模式确保资源被正确释放。
- **功能完整**：支持激活设备、设置 IPv4/IPv6 地址、获取 MAC 地址以及读写网络数据包。

## 开始使用

### 安装

你可以通过 NuGet 包管理器来安装 `TapTunHelperCsharp`。

**Package Manager (Visual Studio):**
```powershell
NuGet\Install-Package TapTunHelperCsharp
```

### 示范

```csharp
using TapTunHelperCsharp;
using System;
using System.Text;

using var tapTun = new TapTun("网卡名称");

Console.WriteLine($"[INFO] Device opened: {tapTun.DeviceInfo.IfName}");

// 激活设备
if (!tapTun.Activate())
{
    Console.WriteLine("[ERROR] Failed to activate device.");
    return;
}
Console.WriteLine("[INFO] Device activated.");

// 设置 IP 地址
if (!tapTun.SetIPAddress("10.0.8.1", "255.255.255.0"))
{
    Console.WriteLine("[ERROR] Failed to set IP address.");
    return;
}
Console.WriteLine("[INFO] IP address set to 10.0.8.1");

// 获取 MAC 地址
var macAddress = tapTun.GetMacAddress();
if (macAddress != null)
{
    Console.WriteLine($"[INFO] MAC Address: {BitConverter.ToString(macAddress)}");
}

// 循环读取数据包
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
            // 在这里处理你的数据包...
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR] An error occurred while reading: {ex.Message}");
        break;
    }
}
```