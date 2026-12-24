using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrSet. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrSet", Vtable = 0x2A43348)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ChrSet
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
}
