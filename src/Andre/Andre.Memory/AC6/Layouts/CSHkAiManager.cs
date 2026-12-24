using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSHkAiManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSHkAiManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSHkAiManager
{
    [FieldOffset(0x20)]
    public CSHkAiManager_20* Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
