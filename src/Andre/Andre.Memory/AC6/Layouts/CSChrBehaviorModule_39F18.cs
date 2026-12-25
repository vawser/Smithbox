using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrBehaviorModule points to at 0x39F18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSChrBehaviorModule+39F18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSChrBehaviorModule_39F18
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSChrBehaviorModule+39F18.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
