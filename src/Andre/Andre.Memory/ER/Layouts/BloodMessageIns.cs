using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::BloodMessageIns</summary>
[GameClass("CS::BloodMessageIns", Vtable = 0x29CD9E8, Size = 0x8D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8D0)]
public unsafe struct BloodMessageIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: add 200h; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x80)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    [FieldOffset(0x4A0)]
    public FXHGSfxCtrl FXHGSfxCtrl_4A0;
}
