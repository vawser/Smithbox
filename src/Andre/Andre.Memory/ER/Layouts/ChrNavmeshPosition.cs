using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x1F0. It has no vtable, so the game doesn't tell its name. Finds the navmesh face the character stands on.</summary>
[GameClass("CS::ChrIns+1F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrNavmeshPosition
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x30)]
    [Source("48C600 stores the character")]
    public ChrIns* Owner;
}
