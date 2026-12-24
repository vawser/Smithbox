using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SummonMsgData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SummonMsgData", Vtable = 0x2AD2578)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SummonMsgData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x38)] public ulong Unk_38;
}
