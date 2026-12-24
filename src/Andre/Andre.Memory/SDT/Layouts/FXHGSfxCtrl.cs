using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FX4HG::FXHGSfxCtrl</summary>
[GameClass("FX4HG::FXHGSfxCtrl", Vtable = 0x296FD88, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
public unsafe struct FXHGSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;
}
