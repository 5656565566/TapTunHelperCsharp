using System.Runtime.InteropServices;

namespace TapTunHelperCsharp;

/// <summary>
/// 提供对 taptun 本地库的 C# 封装，用于操作 TAP/TUN 虚拟网络设备。
/// 此类不是线程安全的。请确保在单个线程中使用实例，或在访问实例时自行实现同步机制。
/// </summary>
public class TapTun : IDisposable
{
    private IntPtr _deviceHandle = IntPtr.Zero;
    private TapTunDeviceStruct _deviceInfo;
    private bool _disposed = false;

    /// <summary>
    /// 获取设备的详细信息，如接口名称、索引等。
    /// 这些信息在设备打开和激活后被填充。
    /// </summary>
    public TapTunDeviceStruct DeviceInfo => _deviceInfo;

    /// <summary>
    /// 打开第一个可用的 TAP 设备并初始化实例。
    /// </summary>
    /// <param name="name">网卡设备名称</param>
    /// <exception cref="Exception">如果无法打开设备，则抛出异常。请确保驱动已正确安装且程序有足够权限。</exception>
    public TapTun(string name)
    {
        _deviceHandle = NativeMethods.TapTun_Open(name);
        if (_deviceHandle == IntPtr.Zero)
        {
            throw new Exception("Failed to open TAP device. Ensure the driver is installed and you have permissions.");
        }

        // 将 C 指针指向的结构体内容复制到 C# 的 struct 中
        _deviceInfo = Marshal.PtrToStructure<TapTunDeviceStruct>(_deviceHandle);
    }

    /// <summary>
    /// 激活网络接口。
    /// 成功激活后，设备的 LUID 和接口索引等信息会被更新。
    /// </summary>
    /// <returns>如果成功激活则返回 true，否则返回 false。</returns>
    public bool Activate()
    {
        int result = NativeMethods.TapTun_Activate(_deviceHandle);
        if (result == 0)
        {
            // 激活后，C 库会更新 LUID 和 Index，我们需要重新读取以刷新我们的 deviceInfo
            _deviceInfo = Marshal.PtrToStructure<TapTunDeviceStruct>(_deviceHandle);
            return true;
        }
        return false;
    }

    /// <summary>
    /// 为设备设置 IPv4 地址和子网掩码。
    /// </summary>
    /// <param name="ip">IPv4 地址字符串 (例如 "10.0.8.1")。</param>
    /// <param name="mask">子网掩码字符串 (例如 "255.255.255.0")。</param>
    /// <returns>如果设置成功则返回 true，否则返回 false。</returns>
    public bool SetIPAddress(string ip, string mask)
    {
        return NativeMethods.TapTun_SetIPAddress(_deviceHandle, ip, mask) == 0;
    }

    /// <summary>
    /// 为设备设置 IPv6 地址。
    /// </summary>
    /// <param name="ipv6">IPv6 地址字符串 (例如 "fd00::1")。</param>
    /// <param name="prefixLength">子网前缀长度 (例如 64)。</param>
    /// <returns>如果设置成功则返回 true，否则返回 false。</returns>
    public bool SetIPAddressV6(string ipv6, int prefixLength)
    {
        return NativeMethods.TapTun_SetIPAddressV6(_deviceHandle, ipv6, prefixLength) == 0;
    }

    /// <summary>
    /// 获取设备的 MAC 地址。
    /// </summary>
    /// <returns>一个包含 6 字节 MAC 地址的数组，如果失败则返回 null。</returns>
    public byte[]? GetMacAddress()
    {
        byte[] macAddress = new byte[6];
        if (NativeMethods.TapTun_GetMacAddress(_deviceHandle, macAddress) == 0)
        {
            return macAddress;
        }
        return null;
    }

    /// <summary>
    /// 从设备读取一个数据包 (此为阻塞操作)。
    /// </summary>
    /// <param name="buffer">用于接收数据的缓冲区。</param>
    /// <returns>成功读取的字节数；如果发生错误，则返回一个负值。</returns>
    public int Read(byte[] buffer)
    {
        return NativeMethods.TapTun_Read(_deviceHandle, buffer, buffer.Length);
    }

    /// <summary>
    /// 从设备读取一个数据包到 Span<byte> (此为阻塞操作)。
    /// </summary>
    /// <param name="buffer">用于接收数据的内存片段。</param>
    /// <returns>成功读取的字节数；如果发生错误，则返回一个负值。</returns>
    public int Read(Span<byte> buffer)
    {
        byte[] rentedArray = System.Buffers.ArrayPool<byte>.Shared.Rent(buffer.Length);
        try
        {
            int bytesRead = NativeMethods.TapTun_Read(_deviceHandle, rentedArray, buffer.Length);
            if (bytesRead > 0)
            {
                // 将读取到的数据复制到目标 span
                rentedArray.AsSpan(0, bytesRead).CopyTo(buffer);
            }
            return bytesRead;
        }
        finally
        {
            System.Buffers.ArrayPool<byte>.Shared.Return(rentedArray);
        }
    }

    /// <summary>
    /// 向设备写入一个数据包。
    /// </summary>
    /// <param name="data">要写入的数据缓冲区。</param>
    /// <returns>成功写入的字节数；如果发生错误，则返回一个负值。</returns>
    public int Write(byte[] data)
    {
        return NativeMethods.TapTun_Write(_deviceHandle, data, data.Length);
    }

    /// <summary>
    /// 向设备写入一个数据包。
    /// </summary>
    /// <param name="data">要写入的数据。可以使用 `data.AsSpan()` 来获取 `ReadOnlySpan`。</param>
    /// <returns>成功写入的字节数；如果发生错误，则返回一个负值。</returns>
    public int Write(ReadOnlySpan<byte> data)
    {
        // 与 Read 类似，使用 ArrayPool 来避免在堆上分配新数组
        byte[] rentedArray = System.Buffers.ArrayPool<byte>.Shared.Rent(data.Length);
        try
        {
            data.CopyTo(rentedArray);
            return NativeMethods.TapTun_Write(_deviceHandle, rentedArray, data.Length);
        }
        finally
        {
            System.Buffers.ArrayPool<byte>.Shared.Return(rentedArray);
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (_deviceHandle != IntPtr.Zero)
            {
                NativeMethods.TapTun_Close(_deviceHandle);
                _deviceHandle = IntPtr.Zero;
            }
            _disposed = true;
        }
    }

    ~TapTun()
    {
        Dispose(false);
    }
}