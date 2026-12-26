using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAC68. It has no vtable, so the game doesn't tell its name. Looks for navmesh that leads under a floor. NpcThinkParam enableNaviFlg_Underfloor turns it on.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AC68", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiUnderfloorSearch
{
    [FieldOffset(0x0)]
    [Source("constructor 5B2050")]
    public CSAiThink* AiThink;

    /// <summary>Points to the param row ID, with the row 8 bytes after it.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5B2050 stores the address of SprjAiThink.NpcThinkParamId")]
    public nint NpcThinkParam;

    /// <summary>The character is under a floor or about to go there.</summary>
    [FieldOffset(0x10)]
    [Source("5B5F40 sets it for a navmesh face with the attribute 1000h below the character or up to 5 metres ahead of it; 608990 hands it to the character")]
    public bool IsUnderfloor;

    /// <summary>Seconds between two searches; 0.9.</summary>
    [FieldOffset(0x14)]
    [Source("constructor 5B2050; 5B4E40 looks when SearchTimer reaches it")]
    public float SearchInterval;

    /// <summary>Seconds since the last search.</summary>
    [FieldOffset(0x18)]
    [Source("5B4E40 counts it up")]
    public float SearchTimer;
}
