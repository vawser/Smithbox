using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventSosSignCtrl</summary>
[GameClass("CS::CSEventSosSignCtrl", Vtable = 0x2C2E008, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventSosSignCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
}
