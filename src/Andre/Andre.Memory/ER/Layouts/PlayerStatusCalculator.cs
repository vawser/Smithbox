using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerStatusCalculator</summary>
[GameClass("CS::PlayerStatusCalculator", Vtable = 0x2AB3BB0, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct PlayerStatusCalculator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF4)]
    public byte Unk_F4;
}
