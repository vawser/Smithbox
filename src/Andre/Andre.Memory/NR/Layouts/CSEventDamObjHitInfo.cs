using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventDamObjHitInfo</summary>
[GameClass("CS::CSEventDamObjHitInfo", Vtable = 0x2C2BB80, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventDamObjHitInfo
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
}
