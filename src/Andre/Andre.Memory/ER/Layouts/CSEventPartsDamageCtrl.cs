using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventPartsDamageCtrl</summary>
[GameClass("CS::CSEventPartsDamageCtrl", Vtable = 0x2A79A00, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct CSEventPartsDamageCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
}
