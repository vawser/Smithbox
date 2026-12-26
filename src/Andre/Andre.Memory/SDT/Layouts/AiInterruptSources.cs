using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7460. It has no vtable, so the game doesn't tell its name. Interrupts that are waiting for the next check.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7460", Size = 0x228)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct AiInterruptSources
{
    [FieldOffset(0x0)]
    [Source("5B48E0 asks it, set after constructor 5B1FD0")]
    public CSTargetingSystem* TargetingSystem;

    /// <summary>The character ran into a wall for enemies in this frame.</summary>
    [FieldOffset(0x8)]
    [Source("9F3FF0 has 5B45E0 set it through 7E4F50 when the character touches a body whose hit material is 0Bh; 5B48E0 raises interrupt 21 for it, INTERUPT_HitEnemyWall in the game's scripts")]
    public bool HasHitWall;

    /// <summary>The character parried an attack in this frame.</summary>
    [FieldOffset(0x9)]
    [Source("B69D80 has 5B46B0 set it through 7E4F70 when 9E5FD0 finds a parry; 5B48E0 raises interrupt 22 for it, INTERUPT_SuccessParry in the game's scripts")]
    public bool HasParried;

    [FieldOffset(0xA)]
    [Source("608990 stores a value of the route manager in it; 5B48E0 raises interrupt 27 for it, INTERUPT_StraightByPath in the game's scripts")]
    public bool IsStraightByPath;

    /// <summary>The offset of the character's animation IDs changed. Nothing was found that sets it.</summary>
    [FieldOffset(0xB)]
    [Source("5B48E0 raises interrupt 28 for it, INTERUPT_ChangedAnimIdOffset in the game's scripts; 5B27C0 clears it")]
    public bool HasAnimationOffsetChanged;

    /// <summary>A throw of the character succeeded in this frame.</summary>
    [FieldOffset(0xC)]
    [Source("BE2D60 and 7FAB00 have 5B46C0 set it through 7E4F90 when a throw begins; 5B48E0 raises interrupt 29 for it, INTERUPT_SuccessThrow in the game's scripts")]
    public bool HasThrown;

    /// <summary>The target was in sight at the last check.</summary>
    [FieldOffset(0xD)]
    [Source("5B48E0 compares it with the present state and raises interrupt 31, INTERUPT_LoseSightTarget in the game's scripts")]
    public bool WasTargetInSight;

    /// <summary>No path was found.</summary>
    [FieldOffset(0xE)]
    [Source("5BC180 has 5B45D0 set it; 5B48E0 raises interrupt 54 for it, INTERUPT_FindFailedPath in the game's scripts")]
    public bool HasFailedPath;

    /// <summary>The character walked to the end of a path that doesn't reach the goal.</summary>
    [FieldOffset(0xF)]
    [Source("5BBE40 has 5B4690 set it; 5B48E0 raises interrupt 45 for it, INTERUPT_MovedEnd_OnFailedPath in the game's scripts")]
    public bool HasMoveEndedOnFailedPath;

    [FieldOffset(0x10)]
    [Source("5B4A80 sets it when a script took the interrupt, 5B4DF0 clears it")]
    public bool IsInterruptHandled;

    /// <summary>The character entered a trigger region of another character.</summary>
    [FieldOffset(0x11)]
    [Source("5B48E0 raises interrupt 48 for it, INTERUPT_InvadeTriggerRegion in the game's scripts")]
    public bool HasInvadedRegion;

    /// <summary>The character left a trigger region of another character.</summary>
    [FieldOffset(0x12)]
    [Source("5B48E0 raises interrupt 49 for it, INTERUPT_LeaveTriggerRegion in the game's scripts")]
    public bool HasLeftRegion;

    /// <summary>Places in the list of entered regions that are in use.</summary>
    [FieldOffset(0x14)]
    [Source("5B45F0 adds the slot it took; InvadedRegionCount counts them")]
    public fixed int InvadedSlots[16];

    /// <summary>Places in the list of entered regions that are free.</summary>
    [FieldOffset(0x54)]
    [Source("5B45F0 takes the last one, 5B27C0 fills it again")]
    public fixed int FreeInvadedSlots[16];

    /// <summary>First of the regions that were entered in this frame.</summary>
    [FieldOffset(0x94)]
    [Source("5B45F0 stores the region in one of 16 entries of 8 bytes")]
    public AiTriggerRegionId FirstInvadedRegion;

    /// <summary>Trigger regions that were entered in this frame.</summary>
    [FieldOffset(0x114)]
    [Source("AI Lua GetInvadeTriggerRegionInfoNum")]
    public int InvadedRegionCount;

    /// <summary>Number of entries in FreeInvadedSlots.</summary>
    [FieldOffset(0x118)]
    [Source("5B45F0 counts it down")]
    public int FreeInvadedCount;

    /// <summary>Places in the list of left regions that are in use.</summary>
    [FieldOffset(0x11C)]
    [Source("5B4640 adds the slot it took; LeftRegionCount counts them")]
    public fixed int LeftSlots[16];

    /// <summary>Places in the list of left regions that are free.</summary>
    [FieldOffset(0x15C)]
    [Source("5B4640 takes the last one, 5B27C0 fills it again")]
    public fixed int FreeLeftSlots[16];

    /// <summary>First of the regions that were left in this frame.</summary>
    [FieldOffset(0x19C)]
    [Source("5B4640 stores the region in one of 16 entries of 8 bytes")]
    public AiTriggerRegionId FirstLeftRegion;

    /// <summary>Trigger regions that were left in this frame.</summary>
    [FieldOffset(0x21C)]
    [Source("count of the list that the assertion calls m_leaveRegionInfoList; 5B27C0 clears it each frame")]
    public int LeftRegionCount;

    /// <summary>Number of entries in FreeLeftSlots.</summary>
    [FieldOffset(0x220)]
    [Source("5B4640 counts it down")]
    public int FreeLeftCount;
}
