using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrSlotSys. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrSlotSys", Vtable = 0x2A43E10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrSlotSys
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
