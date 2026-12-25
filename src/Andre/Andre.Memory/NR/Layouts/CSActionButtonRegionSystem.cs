using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSActionButtonRegionSystemImp</summary>
[GameClass("CS::CSActionButtonRegionSystemImp", Vtable = 0x2C79648, Size = 0x490)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct CSActionButtonRegionSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to CS::CSActionButtonRegionSystemImp+28; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x460)]
    public nint DLNonCopyable;
}
