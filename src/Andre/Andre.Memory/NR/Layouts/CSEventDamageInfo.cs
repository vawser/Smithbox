using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventDamageInfo</summary>
[GameClass("CS::CSEventDamageInfo", Vtable = 0x2C2BB68, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventDamageInfo
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
}
