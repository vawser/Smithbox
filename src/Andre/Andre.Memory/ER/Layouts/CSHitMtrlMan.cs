using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHitMtrlManImp</summary>
[GameClass("CS::CSHitMtrlManImp", Vtable = 0x2A5DF78, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSHitMtrlMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ushort Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public HitMtrlConv* HitMtrlConv;
}
