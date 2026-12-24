using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4DelayDeleteManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4DelayDeleteManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FD4DelayDeleteManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x34)]
    public uint Unk_34;
}
