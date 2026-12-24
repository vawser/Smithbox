using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventTurnCtrl</summary>
[GameClass("CS::CSEventTurnCtrl", Vtable = 0x2A7A7D0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventTurnCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
}
