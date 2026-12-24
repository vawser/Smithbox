using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4PerfManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4PerfManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct FD4PerfManager
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public float Unk_30;
}
