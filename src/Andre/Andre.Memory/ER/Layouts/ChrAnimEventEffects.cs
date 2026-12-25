using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x198. It has no vtable, so the game doesn't tell its name. Up to 8 effects started by animation events that go on for some time</summary>
[GameClass("CS::ChrIns+198")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct ChrAnimEventEffects
{
    [FieldOffset(0x0)]
    [Source("3E5570 passes it to 3F0A20")]
    public ChrIns* Owner;

    /// <summary>Number of effects running, 8 at most.</summary>
    [FieldOffset(0x418)]
    [Source("3E5570 runs that many entries of 80h bytes from 10 on")]
    public ulong EntryCount;
}
