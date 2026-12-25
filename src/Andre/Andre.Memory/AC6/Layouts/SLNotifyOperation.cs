using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLNotifyOperation</summary>
[GameClass("SaveLoad2::SLNotifyOperation", Vtable = 0x419BF20, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLNotifyOperation
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLNonCopyable;
}
