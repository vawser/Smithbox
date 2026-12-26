using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7690. It has no vtable, so the game doesn't tell its name. One distance or angle that the target must not leave. The game calls it TargetOutOfRangeWatcher::Param.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7690", Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct AiOutOfRangeWatch
{
    /// <summary>0 unused, 1 distance, 2 angle.</summary>
    [FieldOffset(0x0)]
    [Source("5B6E00 picks the check by it")]
    public int Kind;

    /// <summary>Smallest distance to the target in metres.</summary>
    [FieldOffset(0x4)]
    [Source("5B6C40; debug text minRange")]
    public float MinDistance;

    /// <summary>Largest distance to the target in metres.</summary>
    [FieldOffset(0x8)]
    [Source("5B6C40; debug text maxRange")]
    public float MaxDistance;

    /// <summary>Middle of the allowed directions, in radians from the front of the character.</summary>
    [FieldOffset(0xC)]
    [Source("5B6AE0; debug text baseAngleDeg shows it in degrees")]
    public float BaseAngle;

    /// <summary>Width of the allowed directions in radians.</summary>
    [FieldOffset(0x10)]
    [Source("5B6AE0 allows half of it to each side; debug text angleDeg shows it in degrees")]
    public float AngleWidth;

    /// <summary>Number the script gave the watch.</summary>
    [FieldOffset(0x14)]
    [Source("debug text スロットID; the scripts ask for it with IsTargetOutOfRangeInterruptSlot and IsTargetOutOfAngleInterruptSlot")]
    public int SlotId;

    /// <summary>The target is outside now.</summary>
    [FieldOffset(0x18)]
    [Source("5B7250 and 5B71A0 raise the interrupt only when it was still off")]
    public bool IsOutside;

    /// <summary>How the distance is measured.</summary>
    [FieldOffset(0x19)]
    [Source("5B6C40 measures the distance like AI Lua GetDist while it is set and otherwise like GetOriginDist")]
    public bool UsesGetDist;

    /// <summary>Place in the list; -1 while it is unused.</summary>
    [FieldOffset(0x1A)]
    [Source("5B68F0 and 5B6820 store the place of the watch in the list, 5B6D50 sets -1")]
    public sbyte Index;
}
