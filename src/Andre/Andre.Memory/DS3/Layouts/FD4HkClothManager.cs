using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4HkClothManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4HkClothManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct FD4HkClothManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public FD4HkClothManager_10* Unk_10;

    [FieldOffset(0x18)]
    public FD4HkClothManager_18* Unk_18;

    [FieldOffset(0x20)]
    public FD4HkClothManager_20* Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
