using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::GestureGameData</summary>
[GameClass("NS_SPRJ::GestureGameData", Vtable = 0x27C4070, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GestureGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
