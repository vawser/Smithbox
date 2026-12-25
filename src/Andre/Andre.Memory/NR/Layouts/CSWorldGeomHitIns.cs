using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomHitIns. Collision of a static asset, handled as map collision</summary>
[GameClass("CS::CSWorldGeomHitIns", Vtable = 0x2C34418, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSWorldGeomHitIns
{
    [FieldOffset(0x0)]
    public HitInsBase Base;

    /// <summary>The asset.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 71D590 stores its asset")]
    public CSWorldGeomStaticIns* Owner;

    /// <summary>Shared files with the collision.</summary>
    [FieldOffset(0x20)]
    [Source("71D590 copies the asset's resource object")]
    public nint Resource;

    /// <summary>Not named yet. Seen: address passed as rcx to 677590; address passed as rcx to 677760; address passed as rdx to 704170.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and -9); changed by a calculation with itself (or a calculation with CS::CSWorldGeomHitIns+B8); bits 1 tested.</summary>
    [FieldOffset(0xB8)]
    public byte Unk_B8;

    /// <summary>Collision body in the physics world.</summary>
    [FieldOffset(0xC0)]
    [Source("71F0A0 makes it with 71F5B0, 71FA90 releases it with its use counter in Resource (+198), 71E610 draws it")]
    public nint Collision;

    /// <summary>Second collision body, made from the asset's other collision file.</summary>
    [FieldOffset(0xC8)]
    [Source("71F0A0 makes it with 71F5B0, 71FAF6 releases it with the second use counter in Resource (+19C), 71E610 draws it")]
    public nint SecondCollision;

    /// <summary>Load step: 2 collision loaded, 4 both collisions loaded, others are on the way.</summary>
    [FieldOffset(0xD0)]
    [Source("the step function 71F0A0 changes it step by step, 71D7F0 compares it with the wanted step")]
    public byte LoadStep;

    /// <summary>Load step wanted for the collision.</summary>
    [FieldOffset(0xD1)]
    [Source("71D7F0 sets it to 0, 2 or 4")]
    public byte WantedLoadStep;

    /// <summary>
    /// Bit 0: IsEnabled. The collision is on (71F0A0 takes it over from the wanted flag; the collision is unloaded while it is clear)<br/>
    /// Bit 1: IsEnableWanted. The collision should be on (EMEVD 2005[03] Change Asset Enable State ends in 71E5C0, which writes it)<br/>
    /// Bit 3: HasNoSecondCollision. The second collision is never loaded for this asset (71D590 sets it with the asset, 71D7F0 never asks for step 4 while it is set)<br/>
    /// Bit 5: IsCollisionInUse. The first collision file is held (75DF0AD counts the use of the collision file up and down with it (Resource +198))<br/>
    /// Bit 6: IsSecondCollisionInUse. The second collision file is held (71FAF6 counts the use of the second file with it (Resource +19C))<br/>
    /// </summary>
    [FieldOffset(0xD2)]
    public byte Flags_D2;
    public readonly bool IsEnabled => (Flags_D2 >> 0 & 1) != 0;
    public readonly bool IsEnableWanted => (Flags_D2 >> 1 & 1) != 0;
    public readonly bool HasNoSecondCollision => (Flags_D2 >> 3 & 1) != 0;
    public readonly bool IsCollisionInUse => (Flags_D2 >> 5 & 1) != 0;
    public readonly bool IsSecondCollisionInUse => (Flags_D2 >> 6 & 1) != 0;

    /// <summary>Bit 0: IsBeingRemoved. Both collisions are unloaded while it is set (71E090 sets it, 71F0A0 wants no collision while it is set, 71F570 clears it when the asset loads its collision again)</summary>
    [FieldOffset(0xD4)]
    public byte Flags_D4;
    public readonly bool IsBeingRemoved => (Flags_D4 >> 0 & 1) != 0;
}
