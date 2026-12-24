using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GestureGameData</summary>
[GameClass("CS::GestureGameData", Vtable = 0x29EABB8, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct GestureGameData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
}
