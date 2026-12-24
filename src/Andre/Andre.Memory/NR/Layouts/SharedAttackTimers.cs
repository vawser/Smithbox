using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x28C8. It has no vtable, so the game doesn't tell its name. Time since each attack, shared by all characters with the same model.</summary>
[GameClass("CS::CSWorldAiManagerImp+28C8", Size = 0xC18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC18)]
public unsafe struct SharedAttackTimers
{
    /// <summary>Number of entries in use, at most 128.</summary>
    [FieldOffset(0x0)]
    [Source("26BC60 searches this many entries")]
    public int Count;

    /// <summary>First of 128 entries.</summary>
    [FieldOffset(0x4)]
    [Source("26BC60 searches the entries of 0x18 bytes from here")]
    public SharedAttackTimer First;
}
