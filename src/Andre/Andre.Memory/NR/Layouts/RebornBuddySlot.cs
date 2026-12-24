using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSRebornBuddyManImpl+8 points to at 0x50. It has no vtable, so the game doesn't tell its name. One enemy raised from the dead.</summary>
[GameClass("CS::CSRebornBuddyManImpl+8+50", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct RebornBuddySlot
{
    /// <summary>Handle of the risen character.</summary>
    [FieldOffset(0x0)]
    [Source("3922F0 and 392810 look up the character with it")]
    public ulong RisenHandle;

    /// <summary>0 is being created, 1 active, 2 died and waits, 3 is to be removed, 255 free.</summary>
    [FieldOffset(0x8)]
    [Source("392810 sets 1, 3922F0 sets 2 at the death and 3 after the delay, 38FCE0 sets 255")]
    public byte State;

    /// <summary>Seconds until the dead body is removed.</summary>
    [FieldOffset(0x14)]
    [Source("3922F0 sets it from GameSystemCommonParam.buddyDisappearDelaySec at the death and counts it down")]
    public float RemoveTimer;

    /// <summary>Place where the enemy rises.</summary>
    [FieldOffset(0x20)]
    [Source("391DC0 stores the position of the dead enemy, 392810 places the risen one there")]
    public Vector4 RisePosition;

    /// <summary>Direction of the risen enemy in radians.</summary>
    [FieldOffset(0x30)]
    [Source("391DC0 stores the rotation of the dead enemy, 392810 turns the risen one with it")]
    public float RiseAngle;

    /// <summary>Packed map ID of the place where the enemy rises.</summary>
    [FieldOffset(0x34)]
    [Source("3912D0 converts it with RiseMapPosition when the map is loaded")]
    public int RiseMapId;

    /// <summary>Position of that place in RiseMapId.</summary>
    [FieldOffset(0x38)]
    [Source("3912D0 converts it to RisePosition when the map is loaded")]
    public Vector3 RiseMapPosition;

    /// <summary>
    /// Bit 0: IsPlaced. RisePosition is valid (3912D0 sets it once RiseMapPosition could be converted and moves the risen enemy there)<br/>
    /// Bit 1: IsActivationNoticePending. The other players still have to be told that the enemy is active (392810 sets it when the enemy becomes active; the next update tells the other players and clears it)<br/>
    /// </summary>
    [FieldOffset(0x44)]
    public byte Flags_44;
    public readonly bool IsPlaced => (Flags_44 >> 0 & 1) != 0;
    public readonly bool IsActivationNoticePending => (Flags_44 >> 1 & 1) != 0;
}
