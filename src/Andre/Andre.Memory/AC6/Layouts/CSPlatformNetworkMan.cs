using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPlatformNetworkMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPlatformNetworkMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEB)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xEA)]
    public byte Unk_EA;
}
