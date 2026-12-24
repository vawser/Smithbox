using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPlayerMenuCtrl", Vtable = 0x2C3EBE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSPlayerMenuCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x14)] public uint Unk_14;
    [FieldOffset(0x18)] public uint Unk_18;

    /// <summary>vtable of an embedded CS::CSChrMenuFlags, whose own fields aren't traced</summary>
    [FieldOffset(0x20)] public nint ChrMenuFlags;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x40)] public uint Unk_40;
}
