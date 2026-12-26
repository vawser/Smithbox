using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAC90. It has no vtable, so the game doesn't tell its name. Watches the map object the character stands on for breaking.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AC90", Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct AiAssetBreakWatch
{
    /// <summary>The object broke in part in this frame. Objects here have only one part, so it normally stays off.</summary>
    [FieldOffset(0x18)]
    [Source("5B4A50 raises interrupt 36 for it, INTERUPT_UnstableFloor in the game's scripts")]
    public bool IsPartlyBroken;

    /// <summary>The object broke in this frame.</summary>
    [FieldOffset(0x19)]
    [Source("5B4A50 raises interrupt 37 for it, INTERUPT_BreakFloor in the game's scripts")]
    public bool HasBroken;

    /// <summary>The watched object; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 5B2120 sets -1 beside EntityId")]
    public int ObjectHandle;

    /// <summary>Entity ID of the object.</summary>
    [FieldOffset(0x34)]
    [Source("AI Lua GetRideObjEntityID reads it")]
    public int EntityId;

    [FieldOffset(0x40)]
    [Source("constructor 5B2120")]
    public SprjFixedPosTarget Target;
}
