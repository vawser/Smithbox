using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::HitIns. One collision part of a map, with a simple (low) and a detailed (high) version</summary>
[GameClass("NS_SPRJ::HitIns", Vtable = 0x2A1B888, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct HitIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>The part in the map file.</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded NS_SPRJ::SprjMsbPartsHit, whose own fields aren't traced")]
    public nint Part;

    /// <summary>Map file the collision comes from.</summary>
    [FieldOffset(0x58)]
    [Source("9B5310 stores it, 9B5A50 looks the part up in it")]
    public MsbResCap* Msb;

    /// <summary>Number of the collision in the map file.</summary>
    [FieldOffset(0x68)]
    [Source("9B5310 stores it, 9B5A50 looks up the collision with this number")]
    public short PartIndex;

    /// <summary>Number of the map block among all blocks.</summary>
    [FieldOffset(0x6B)]
    [Source("9B5310 stores it, 9BDF00 compares it with the number of the block")]
    public sbyte BlockIndex;

    /// <summary>Draw groups of the collision, one bit each.</summary>
    [FieldOffset(0x70)]
    [Source("9B5310 copies them from the map file; 9F5820 gives them to the character that stands on it")]
    public fixed uint DrawGroups[8];

    /// <summary>Groups that are shown when the player stands on the collision, one bit each.</summary>
    [FieldOffset(0x90)]
    [Source("9B5310 copies them from the map file; 9F5820 gives them to the character that stands on it")]
    public fixed uint DisplayGroups[8];

    /// <summary>Groups that keep the collision loaded, one bit each.</summary>
    [FieldOffset(0xB0)]
    [Source("9B5310 copies them from the map file; 9F5820 gives them to the character that stands on it")]
    public fixed uint BackreadGroups[8];

    /// <summary>Bit 0: CanBeGround. Characters can stand on it (9B5310 sets it for hit filters 8, 17 and 27; 9F5820 takes no other collision as ground)</summary>
    [FieldOffset(0xD8)]
    public byte Flags_D8;
    public readonly bool CanBeGround => (Flags_D8 >> 0 & 1) != 0;

    /// <summary>Entity ID; -1 for none.</summary>
    [FieldOffset(0xDC)]
    [Source("9B5310 takes it from the entity data of the part")]
    public int EntityId;

    /// <summary>Loading state of the low version; 8 when it is loaded.</summary>
    [FieldOffset(0xF0)]
    [Source("9B9A90 waits for 8 before it uses the low version")]
    public sbyte LowState;

    /// <summary>Loading state of the high version; 8 when it is loaded.</summary>
    [FieldOffset(0x158)]
    [Source("9B9A90 waits for 8 before it uses the high version")]
    public sbyte HighState;

    /// <summary>Bit 0: IsEnabled. The collision takes part in the physics (9B9A90 adds the bodies to the physics world or takes them out when it changes)</summary>
    [FieldOffset(0x1B0)]
    public byte Flags_1B0;
    public readonly bool IsEnabled => (Flags_1B0 >> 0 & 1) != 0;

    /// <summary>The collision shall take part in the physics.</summary>
    [FieldOffset(0x1B1)]
    [Source("9B9A90 copies it to IsEnabled while the layer of the part is in use")]
    public bool IsEnableWanted;

    /// <summary>
    /// Bit 0: HasNoHighVersion. Only the low version is used (9B7650 sets it for every hit filter except 8; 9B79A0 then asks for the low version instead)<br/>
    /// Bit 1: IsNeverLoaded. The collision is not loaded by the block's groups (9B7650 sets it for hit filter 24; 9B79A0 then asks for nothing)<br/>
    /// </summary>
    [FieldOffset(0x1B4)]
    public byte Flags_1B4;
    public readonly bool HasNoHighVersion => (Flags_1B4 >> 0 & 1) != 0;
    public readonly bool IsNeverLoaded => (Flags_1B4 >> 1 & 1) != 0;

    /// <summary>0 not loaded, 1 loading the low version, 2 low version in use, 3 loading the high version, 4 high version in use, 5 going back to the low version, 6 and 7 unloading.</summary>
    [FieldOffset(0x1B5)]
    [Source("9B9A90 moves it towards TargetBackreadState; debug text 9BA4E0")]
    public sbyte BackreadState;

    /// <summary>0 not loaded, 2 low version, 4 high version.</summary>
    [FieldOffset(0x1B6)]
    [Source("9B79A0 sets it; debug text 9BA4E0")]
    public sbyte TargetBackreadState;

    /// <summary>
    /// Bit 0: IsAabbDrawn. Debug drawing of the bounding box (debug text 9BA4E0 prints it as IsDispAabb)<br/>
    /// Bit 1: IsLowHitDrawn. Debug drawing of the low version (debug text 9BA4E0 prints it as IsDispLoHitRigid)<br/>
    /// Bit 2: IsHighHitDrawn. Debug drawing of the high version (debug text 9BA4E0 prints it as IsDispHiHitRigid)<br/>
    /// Bit 3: IsFallAssistHitDrawn. Debug drawing of the bodies that help with falls (debug text 9BA4E0 prints it as IsDispFallAssistantHitRigid)<br/>
    /// Bit 7: IsForcedOff. The collision is switched off, whatever else is set (9B9A90 then unloads the collision and takes it out of the physics world)<br/>
    /// </summary>
    [FieldOffset(0x1B7)]
    public byte Flags_1B7;
    public readonly bool IsAabbDrawn => (Flags_1B7 >> 0 & 1) != 0;
    public readonly bool IsLowHitDrawn => (Flags_1B7 >> 1 & 1) != 0;
    public readonly bool IsHighHitDrawn => (Flags_1B7 >> 2 & 1) != 0;
    public readonly bool IsFallAssistHitDrawn => (Flags_1B7 >> 3 & 1) != 0;
    public readonly bool IsForcedOff => (Flags_1B7 >> 7 & 1) != 0;

    /// <summary>Bit 1: IsWallHitDrawn. Debug drawing of the walls (debug text 9BA4E0 prints it as IsDispWallHit)</summary>
    [FieldOffset(0x1B8)]
    public byte Flags_1B8;
    public readonly bool IsWallHitDrawn => (Flags_1B8 >> 1 & 1) != 0;
}
