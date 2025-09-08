namespace TapTunHelperCsharp;

public class Packet(byte[] buffer, int length)
{
    public byte[] Buffer { get; } = buffer;

    public int Length { get; } = length;
}