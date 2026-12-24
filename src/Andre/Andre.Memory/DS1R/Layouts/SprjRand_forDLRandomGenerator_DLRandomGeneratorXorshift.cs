using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::SprjRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorXorshift&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::SprjRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorXorshift>", Vtable = 0x12CB088)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;
}
