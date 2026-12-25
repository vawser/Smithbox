using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGeomHitIns. Collision of a static asset, handled as map collision</summary>
[GameClass("CS::CSWorldGeomHitIns", Vtable = 0x2A8C2E8, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSWorldGeomHitIns
{
    [FieldOffset(0x0)]
    public HitInsBase Base;

    /// <summary>The asset.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 6E19E0 stores its asset")]
    public CSWorldGeomStaticIns* Owner;

    /// <summary>Shared files with the collision.</summary>
    [FieldOffset(0x20)]
    [Source("6E19E0 copies the asset's resource object; 6E23C0 tests the load states of its collision")]
    public nint Resource;

    /// <summary>Not named yet. Seen: address passed as rdx to 6C9410; address passed as rcx to 6622E0; copied to another object.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Collision body in the physics world.</summary>
    [FieldOffset(0xC0)]
    [Source("6E3CC0 releases it with its use counter in Resource (+198), 6E2970 draws it")]
    public nint Collision;

    /// <summary>Second collision body, made from the asset's other collision file.</summary>
    [FieldOffset(0xC8)]
    [Source("6E3CC0 releases it with the second use counter in Resource (+19C)")]
    public nint SecondCollision;

    /// <summary>Load step: 2 collision loaded, 4 both collisions loaded, others are on the way.</summary>
    [FieldOffset(0xD0)]
    [Source("6E3330 changes it step by step, 6E22CA compares it with the wanted step")]
    public byte LoadStep;

    /// <summary>Load step wanted for the collision.</summary>
    [FieldOffset(0xD1)]
    [Source("6E1B60 sets it to 0, 2 or 4")]
    public byte WantedLoadStep;

    /// <summary>
    /// Bit 0: IsEnabled. The collision is on (6E3330 takes it over from the wanted flag; the collision is unloaded while it is clear)<br/>
    /// Bit 1: IsEnableWanted. The collision should be on (EMEVD 2005[03] Change Asset Enable State ends in 6E2920, which writes it)<br/>
    /// Bit 3: HasNoSecondCollision. The second collision is never loaded for this asset (6E19E0 sets it for a hitCreateType of 0 (6E19C0), 6E1B60 then never asks for step 4)<br/>
    /// Bit 5: IsCollisionInUse. The first collision file is held (6E3CC0 counts the use of the collision file up and down with it)<br/>
    /// Bit 6: IsSecondCollisionInUse. The second collision file is held (6E3CC0 counts the use of the second file with it)<br/>
    /// </summary>
    [FieldOffset(0xD2)]
    public byte Flags_D2;
    public readonly bool IsEnabled => (Flags_D2 >> 0 & 1) != 0;
    public readonly bool IsEnableWanted => (Flags_D2 >> 1 & 1) != 0;
    public readonly bool HasNoSecondCollision => (Flags_D2 >> 3 & 1) != 0;
    public readonly bool IsCollisionInUse => (Flags_D2 >> 5 & 1) != 0;
    public readonly bool IsSecondCollisionInUse => (Flags_D2 >> 6 & 1) != 0;

    /// <summary>Bit 0: IsBeingRemoved. Both collisions are unloaded while it is set (6E3330 wants no collision while it is set, 6E3680 clears it when the asset loads its collision again)</summary>
    [FieldOffset(0xD4)]
    public byte Flags_D4;
    public readonly bool IsBeingRemoved => (Flags_D4 >> 0 & 1) != 0;
}
