using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrBehaviorModule points to at 0x39FE8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSChrBehaviorModule+39FE8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrBehaviorModule_39FE8
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSChrBehaviorModule+39FE8.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Points to a CS::CSChrActLuaFunc</summary>
    [FieldOffset(0x10)]
    public nint ChrActLuaFunc;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
