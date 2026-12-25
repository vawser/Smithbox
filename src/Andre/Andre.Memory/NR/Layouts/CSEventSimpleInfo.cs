using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventSimpleInfo. Small states that event instructions share with the rest of the game.</summary>
[GameClass("CS::CSEventSimpleInfo", Vtable = 0x2C2DFF0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEventSimpleInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("map allocator, 61D5B0 adds through it")]
    public nint PlacementsAllocator;

    /// <summary>Head of the map from character to the place it is moved to at the next update of the event system.</summary>
    [FieldOffset(0x18)]
    [Source("61D5B0 adds a character with two vectors; 61D6E0 gives them to its ChrCtrl as position and rotation and empties the map")]
    public nint PlacementsHead;

    [FieldOffset(0x20)]
    [Source("map size beside its head; 61D6E0 sets it to 0")]
    public long PlacementCount;

    /// <summary>The state the player is put back to.</summary>
    [FieldOffset(0x28)]
    [Source("61D6B0 passes it to the same function as the fade when FadeResetTime is over")]
    public bool FadeResetState;

    /// <summary>Seconds until the player state changed for an event fade is put back, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("counts down in 61D6B0; set by EMEVD 2004[77] and 2004[85]")]
    public float FadeResetTime;

    /// <summary>An event has faded the screen out.</summary>
    [FieldOffset(0x30)]
    [Source("61D490 sets it when the fade alpha is above 0, same use as in ER")]
    public bool IsScreenFaded;

    /// <summary>Not named yet. Seen: returned by 61D480; passed as xmm0 to 7AB100; asked for through 61D480 by 60A1C0.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;
}
