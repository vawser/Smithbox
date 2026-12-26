using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjLuaEventManImp. Its size isn't known: the struct ends at the last field found. Runs the Lua event scripts.</summary>
[GameClass("NS_SPRJ::SprjLuaEventManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSLuaEventMan
{
    /// <summary>The conditions the scripts wait for.</summary>
    [FieldOffset(0x0)]
    [Source("6787B0, 67FC80")]
    public SprjLuaEventObserver* Observer;

    /// <summary>What the scripts call to act on the game.</summary>
    [FieldOffset(0x8)]
    [Source("6787B0")]
    public SprjLuaEventProxy* Proxy;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>The game world stands still, so no events are updated.</summary>
    [FieldOffset(0x28)]
    [Source("67A770 sets it, 67D180 clears it; the map step A75790 calls the first when the game world does not run in this frame, and the condition 669880 then checks nothing")]
    public bool IsWorldPaused;
}
