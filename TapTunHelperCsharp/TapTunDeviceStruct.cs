using System.Runtime.InteropServices;

namespace TapTunHelperCsharp;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
public struct TapTunDeviceStruct
{
    public IntPtr Handle;

    public ulong Luid;

#if !UNITY_EDITOR && !UNITY_STANDALONE && !NET461
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
    public string GuidStr;
#endif

    public uint IfIndex;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
    public string IfName;
}