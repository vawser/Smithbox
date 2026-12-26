using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::EnemyIns points to at 0x2010. It has no vtable, so the game doesn't tell its name. A row of NpcParam</summary>
[GameClass("NS_SPRJ::EnemyIns+2010", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct NpcParamHolder
{
    [FieldOffset(0x0)]
    [Source("A11F60 passes it on as the NpcParam row of ComManipulator")]
    public int NpcParamId;

    /// <summary>The NpcParam row; null when it doesn't exist.</summary>
    [FieldOffset(0x8)]
    [Source("A11F60 reads fields of the row through it")]
    public nint NpcParam;
}
