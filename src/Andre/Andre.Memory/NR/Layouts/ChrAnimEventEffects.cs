using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x1C0. It has no vtable, so the game doesn't tell its name. Up to 8 effects started by animation events that go on for some time</summary>
[GameClass("CS::ChrIns+1C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct ChrAnimEventEffects
{
    [FieldOffset(0x0)]
    [Source("3C4B20 passes it to 3D3DB0")]
    public ChrIns* Owner;

    /// <summary>Number of effects running, 8 at most.</summary>
    [FieldOffset(0x418)]
    [Source("3C4410 adds the entry of an animation event and counts it here")]
    public ulong EntryCount;
}
