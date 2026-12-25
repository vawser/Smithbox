using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSLuaEventMan. Its size isn't known: the struct ends at the last field found. Runs the Lua event scripts.</summary>
[GameClass("CSLuaEventMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSLuaEventMan
{
    /// <summary>Object that takes the messages of the game for the event scripts.</summary>
    [FieldOffset(0x0)]
    [Source("AA2D90 makes it")]
    public nint Observer;

    /// <summary>What the scripts call to act on the game.</summary>
    [FieldOffset(0x8)]
    [Source("constructor AA22A0 makes a CSLuaEventProxy")]
    public CSLuaEventProxy* EventProxy;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
