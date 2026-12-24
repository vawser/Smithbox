using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldObjActManImpl</summary>
[GameClass("NS_SPRJ::SprjWorldObjActManImpl", Vtable = 0x298D9D8, Size = 0x26E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x26E0)]
public unsafe struct SprjWorldObjActMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x26A0)] public ulong Unk_26A0;
    [FieldOffset(0x26A8)] public FD4TimeTemplate_float FD4TimeTemplate_float;
    [FieldOffset(0x26C8)] public byte Unk_26C8;
}
