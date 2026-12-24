using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTestVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTestVolume", Vtable = 0x2F1A2E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXTestVolume
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
}
