using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGeomHitIns. Collision of a static asset, handled as map collision</summary>
[GameClass("CS::CSWorldGeomHitIns", Vtable = 0x38CBB68, Size = 0x260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct CSWorldGeomHitIns
{
    [FieldOffset(0x0)]
    public HitInsBase Base;

    /// <summary>The asset.</summary>
    [FieldOffset(0x30)]
    [Source("constructor C05DF0 stores its asset")]
    public CSWorldGeomStaticIns* Owner;

    /// <summary>Shared files with the collision.</summary>
    [FieldOffset(0x38)]
    [Source("C05DF0 copies the asset's resource object")]
    public nint Resource;

    /// <summary>Not named yet. Seen: address passed as rcx to B759E0; address passed as rdx to BE4070; copied to another object.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or a calculation with CS::CSWorldGeomHitIns+238); and 1; and -3.</summary>
    [FieldOffset(0x238)]
    public uint Unk_238;

    /// <summary>Collision body in the physics world.</summary>
    [FieldOffset(0x240)]
    [Source("C085D0 releases it with the use counter of the file (Resource +284)")]
    public nint Collision;

    /// <summary>Second collision body, made from the asset's other collision file.</summary>
    [FieldOffset(0x248)]
    [Source("C085D0 releases it with the second use counter in Resource (+280)")]
    public nint SecondCollision;

    /// <summary>Load step: 2 collision loaded, 4 both collisions loaded, others are on the way.</summary>
    [FieldOffset(0x250)]
    [Source("C07050 goes through it, C06630 compares it with the wanted step")]
    public byte LoadStep;

    /// <summary>Load step wanted for the collision.</summary>
    [FieldOffset(0x251)]
    [Source("C05FE0 works it out as 0, 2 or 4")]
    public byte WantedLoadStep;

    /// <summary>
    /// Bit 0: IsEnabled. The collision is on (C07050 takes it over from the wanted flag; the collision is unloaded while it is clear)<br/>
    /// Bit 1: IsEnableWanted. The collision should be on (EMEVD 2005[03] Change Asset Enable State ends in C06A10, which writes it)<br/>
    /// Bit 3: HasNoSecondCollision. The second collision is never loaded for this asset (C05DF0 sets it for a hitCreateType of 0 (C05450), C05FE0 then never asks for step 4)<br/>
    /// Bit 5: IsCollisionInUse. The first collision file is held (C085D0 counts the use of the collision file up and down with it)<br/>
    /// Bit 6: IsSecondCollisionInUse. The second collision file is held (C085D0 counts the use of the second file with it)<br/>
    /// </summary>
    [FieldOffset(0x252)]
    public byte Flags_252;
    public readonly bool IsEnabled => (Flags_252 >> 0 & 1) != 0;
    public readonly bool IsEnableWanted => (Flags_252 >> 1 & 1) != 0;
    public readonly bool HasNoSecondCollision => (Flags_252 >> 3 & 1) != 0;
    public readonly bool IsCollisionInUse => (Flags_252 >> 5 & 1) != 0;
    public readonly bool IsSecondCollisionInUse => (Flags_252 >> 6 & 1) != 0;

    /// <summary>Bit 7: IsUnloadForced. The collision is kept unloaded, whatever the other flags say (C068A0 sets it and C07420 clears it; C07050 takes the collision as switched off while it is set)</summary>
    [FieldOffset(0x253)]
    public byte Flags_253;
    public readonly bool IsUnloadForced => (Flags_253 >> 7 & 1) != 0;
}
