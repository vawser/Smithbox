using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSLodImp points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSLodImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSLodImp_28
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
