using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSBattleGroupManImp points to at 0x8. It has no vtable, so the game doesn't tell its name. A group of enemies from an MSB event with a common reward.</summary>
[GameClass("CS::CSBattleGroupManImp+8", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSBattleGroup
{
    /// <summary>Packed map ID the group belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("37F2A0 stores the map the event belongs to")]
    public int MapId;

    /// <summary>Entity or group ID of the enemies that have to die.</summary>
    [FieldOffset(0x20)]
    [Source("37F760 looks for characters with it that are still alive")]
    public uint TargetEntityId;

    /// <summary>Event flag that says the reward was given.</summary>
    [FieldOffset(0x24)]
    [Source("37F310 gives no reward when it is on and sets it after the reward")]
    public uint RewardEventFlag;
}
