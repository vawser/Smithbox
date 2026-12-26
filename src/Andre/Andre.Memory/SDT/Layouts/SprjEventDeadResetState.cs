using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventDeadResetState. How far the restart after a death is.</summary>
[GameClass("NS_SPRJ::SprjEventDeadResetState", Vtable = 0x2991D78, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjEventDeadResetState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 none, 2 return to a map asked for by a script, 4 the player died.</summary>
    [FieldOffset(0x8)]
    [Source("6D9A40 stores it: 68D110 (AI Lua ReturnMapSelect) 2, 69D310 (death of the player) 4, A71190 0 when the map is loaded again; AI Lua GetReturnState returns it")]
    public int State;
}
