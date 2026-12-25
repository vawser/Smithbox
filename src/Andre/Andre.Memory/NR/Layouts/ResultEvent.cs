using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0x1F44. It has no vtable, so the game doesn't tell its name. One event of the expedition.</summary>
[GameClass("CS::ResultTrackData+1F44", Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct ResultEvent
{
    /// <summary>Time of the event in milliseconds.</summary>
    [FieldOffset(0x0)]
    [Source("BEA3F0 stores PlayTime, always later than the event before")]
    public uint Time;

    /// <summary>UserDispLogParam row of the event.</summary>
    [FieldOffset(0x4)]
    [Source("BEA3F0; A60F80 reads the row by it")]
    public int LogId;

    /// <summary>What TargetId is: 0 = nothing, 1 = name of a character, 2 = goods, 3 = weapon, 4 = talisman, 5 = player, 6 = map point, 7 = relic.</summary>
    [FieldOffset(0x8)]
    [Source("8EC750 hands it to 7AB190 with TargetId, which picks the kind of name to show by it; 66E4A0 passes 5 with a PlayerId, 605450 6 with a map point")]
    public byte TargetKind;

    /// <summary>ID of what the event is about: the PlayerId, WorldMapPointParam row, item or name TargetKind says.</summary>
    [FieldOffset(0xC)]
    [Source("BEA3F0; 7AB190 reads it according to TargetKind")]
    public int TargetId;

    /// <summary>Position on the map.</summary>
    [FieldOffset(0x10)]
    [Source("BEA3F0, from the player or the map point")]
    public Vector2 Position;

    /// <summary>Entry in Items, or -1.</summary>
    [FieldOffset(0x18)]
    [Source("BEA3F0 stores what BEC1B0 returns, -1 without an item")]
    public int ItemIndex;
}
