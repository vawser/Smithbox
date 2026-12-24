using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgBlockPlayerList</summary>
[GameClass("NS_SPRJ::FrpgBlockPlayerList", Vtable = 0x281E310, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FrpgBlockPlayerList
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x2C)] public float Unk_2C;
    [FieldOffset(0x35)] public byte Unk_35;
}
