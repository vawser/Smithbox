using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPlayerMenuCtrl", Vtable = 0x2AB27F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x45)]
public unsafe struct CSPlayerMenuCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x14)] public uint Unk_14;
    [FieldOffset(0x3C)] public byte Unk_3C;
    [FieldOffset(0x3D)] public byte Unk_3D;
    [FieldOffset(0x44)] public byte Unk_44;
}
