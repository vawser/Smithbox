using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventPartsDamageCtrl</summary>
[GameClass("CS::CSEventPartsDamageCtrl", Vtable = 0x2C2D2B8, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct CSEventPartsDamageCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x148)] public uint Unk_148;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
}
