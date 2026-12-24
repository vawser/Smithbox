using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FX4HG::FXHGSfxCtrl</summary>
[GameClass("FX4HG::FXHGSfxCtrl", Vtable = 0x27682C0, Size = 0x470)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x470)]
public unsafe struct FXHGSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
