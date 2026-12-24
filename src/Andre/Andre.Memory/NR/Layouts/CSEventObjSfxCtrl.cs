using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventObjSfxCtrl</summary>
[GameClass("CS::CSEventObjSfxCtrl", Vtable = 0x2C2D280, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventObjSfxCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
}
