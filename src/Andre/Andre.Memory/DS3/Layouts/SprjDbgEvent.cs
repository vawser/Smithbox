using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjDbgEvent. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjDbgEvent")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct SprjDbgEvent
{
    [FieldOffset(0x1B)]
    public byte Unk_1B;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0x12C)]
    public uint Unk_12C;

    [FieldOffset(0x130)]
    public uint Unk_130;

    [FieldOffset(0x134)]
    public uint Unk_134;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x13C)]
    public uint Unk_13C;
}
