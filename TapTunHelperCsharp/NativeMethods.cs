using System.Runtime.InteropServices;

namespace TapTunHelperCsharp;

internal static partial class NativeMethods
{
    private const string LibraryName = "taptun";

    [LibraryImport(LibraryName, EntryPoint = "TapTun_Open", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial IntPtr TapTun_Open(string name);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_GetMacAddress")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial int TapTun_GetMacAddress(IntPtr device, [Out] byte[] mac_address);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_Read")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial int TapTun_Read(IntPtr device, [Out] byte[] buffer, int bufferSize);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_Write")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial int TapTun_Write(IntPtr device, [In] byte[] data, int dataSize);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_SetIPAddress")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial int TapTun_SetIPAddress(IntPtr device, [MarshalAs(UnmanagedType.LPStr)] string ip, [MarshalAs(UnmanagedType.LPStr)] string mask);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_SetIPAddressV6")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial int TapTun_SetIPAddressV6(IntPtr device, [MarshalAs(UnmanagedType.LPStr)] string ipv6, int prefixLength);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_Activate")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial int TapTun_Activate(IntPtr device);

    [LibraryImport(LibraryName, EntryPoint = "TapTun_Close")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    public static partial void TapTun_Close(IntPtr device);
}