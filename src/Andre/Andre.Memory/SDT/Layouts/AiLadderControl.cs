using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAC20. It has no vtable, so the game doesn't tell its name. Looks for ladders and keeps track of climbing.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AC20", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiLadderControl
{
    [FieldOffset(0x0)]
    [Source("constructor 5B20E0")]
    public CSAiThink* AiThink;

    /// <summary>Points to the param row ID, with the row 8 bytes after it.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5B20E0 stores the address of SprjAiThink.NpcThinkParamId")]
    public nint NpcThinkParam;

    /// <summary>A ladder was found in this frame.</summary>
    [FieldOffset(0x10)]
    [Source("5B4F20 sets it, 60C460 raises interrupt 25 for it")]
    public bool HasFoundLadder;

    /// <summary>The ladder the character uses; -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("5B4F20 stores the handle of the ladder it finds; AI Lua SetPosAngBy1stNearObjDmyId")]
    public int LadderHandle;

    /// <summary>Seconds between two searches; 0.7.</summary>
    [FieldOffset(0x1C)]
    [Source("5B4F20 looks for a ladder when SearchTimer reaches it")]
    public float SearchInterval;

    /// <summary>Seconds since the last search.</summary>
    [FieldOffset(0x20)]
    [Source("5B4F20 counts it up")]
    public float SearchTimer;
}
