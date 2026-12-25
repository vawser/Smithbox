using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ActionCtrl</summary>
[GameClass("CS::ActionCtrl", Vtable = 0x37D7010, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ActionCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 6FA1D0 virtual CS::ActionCtrl[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 6FA380 virtual CS::ActionCtrl[20]; shr 1.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
