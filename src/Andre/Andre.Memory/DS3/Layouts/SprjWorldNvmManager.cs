using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjWorldNvmManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjWorldNvmManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x174C)]
public unsafe struct SprjWorldNvmManager
{
    [FieldOffset(0x1680)]
    public ulong Unk_1680;

    [FieldOffset(0x1688)]
    public uint Unk_1688;

    [FieldOffset(0x1690)]
    public ulong Unk_1690;

    [FieldOffset(0x1698)]
    public uint Unk_1698;

    [FieldOffset(0x16A0)]
    public ulong Unk_16A0;

    [FieldOffset(0x16A8)]
    public ulong Unk_16A8;

    [FieldOffset(0x16B0)]
    public ulong Unk_16B0;

    [FieldOffset(0x16B8)]
    public ulong Unk_16B8;

    [FieldOffset(0x16C0)]
    public uint Unk_16C0;

    [FieldOffset(0x16E8)]
    public ulong Unk_16E8;

    [FieldOffset(0x1730)]
    public ulong Unk_1730;

    [FieldOffset(0x1740)]
    public ulong Unk_1740;

    [FieldOffset(0x174B)]
    public byte Unk_174B;
}
