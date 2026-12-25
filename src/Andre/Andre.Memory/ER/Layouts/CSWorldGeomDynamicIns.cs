using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGeomDynamicIns. An asset that can move, break, play animations or be used</summary>
[GameClass("CS::CSWorldGeomDynamicIns", Vtable = 0x2A89378, Size = 0x5B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5B0)]
public unsafe struct CSWorldGeomDynamicIns
{
    [FieldOffset(0x0)]
    public CSWorldGeomIns Base;

    /// <summary>Hit points left; the asset breaks at 0.</summary>
    [FieldOffset(0x430)]
    [Source("set-up 6C0DC0 copies the param's hp, hit handler 6BD3B0 subtracts damage, a break sets 0, 6C20E0 refills it")]
    public short Hp;

    /// <summary>
    /// Bit 0: IsSetUp. The model, physics and animation of the asset are ready (set at the end of the set-up 6C0DC0, cleared by 6C1CE0; the update 6C2B40 does nothing without it)<br/>
    /// Bit 2: IsBreakable. The asset can still be broken (set for assets with hp of 0 or more, cleared by the break)<br/>
    /// Bit 3: IsInvulnerable. The asset takes no damage (EMEVD 2005[13] Set Asset Invulnerability writes it through 5E6C00)<br/>
    /// Bit 4: DisablesBreakAtFirstAppear. isDisableBreakForFirstAppear of the param row is on (6BAB80 copies isDisableBreakForFirstAppear (6C5E90))<br/>
    /// Bit 6: CanBreakByPlayer. A player who runs into the asset breaks it (6BAB80 and 6C20E0 copy isBreakByPlayerCollide)<br/>
    /// Bit 7: CanBreakByEnemy. An enemy that runs into the asset breaks it (6BAB80 and 6C20E0 copy isBreakByEnemyCollide)<br/>
    /// </summary>
    [FieldOffset(0x432)]
    public byte Flags_432;
    public readonly bool IsSetUp => (Flags_432 >> 0 & 1) != 0;
    public readonly bool IsBreakable => (Flags_432 >> 2 & 1) != 0;
    public readonly bool IsInvulnerable => (Flags_432 >> 3 & 1) != 0;
    public readonly bool DisablesBreakAtFirstAppear => (Flags_432 >> 4 & 1) != 0;
    public readonly bool CanBreakByPlayer => (Flags_432 >> 6 & 1) != 0;
    public readonly bool CanBreakByEnemy => (Flags_432 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: CanBreakByHugeEnemy. A huge enemy that runs into the asset breaks it (6BAB80 and 6C20E0 copy isBreakByHugeenemyCollide)<br/>
    /// Bit 1: IsBroken. The asset is broken (break 6BF420 sets it, restore 6C20E0 clears it, 6BC0E0 only restores with it)<br/>
    /// Bit 2: IsBreakRequested. The asset breaks on its next update (EMEVD 2005[01] and a hit that takes the last HP set it, the update 6C2B40 then breaks the asset)<br/>
    /// Bit 3: IsCollisionActive. The collision is in the physics world (6C2B40 sets it when it adds the collision to the physics world)<br/>
    /// Bit 4: IsCollisionEnabled. The collision should be on (EMEVD 2005[03] Change Asset Enable State ends in 6BE7D0, which writes it)<br/>
    /// </summary>
    [FieldOffset(0x433)]
    public byte Flags_433;
    public readonly bool CanBreakByHugeEnemy => (Flags_433 >> 0 & 1) != 0;
    public readonly bool IsBroken => (Flags_433 >> 1 & 1) != 0;
    public readonly bool IsBreakRequested => (Flags_433 >> 2 & 1) != 0;
    public readonly bool IsCollisionActive => (Flags_433 >> 3 & 1) != 0;
    public readonly bool IsCollisionEnabled => (Flags_433 >> 4 & 1) != 0;

    /// <summary>
    /// Bit 2: IsBurning. The asset is on fire (6BBE90 sets it with the burn effect 693C80; the burn amount is then read from the effect)<br/>
    /// Bit 3: IsBurnt. The asset has burnt out (6BC510 gives a burn amount of 1 for it, 6BBE90 does not light the asset again)<br/>
    /// </summary>
    [FieldOffset(0x434)]
    public byte Flags_434;
    public readonly bool IsBurning => (Flags_434 >> 2 & 1) != 0;
    public readonly bool IsBurnt => (Flags_434 >> 3 & 1) != 0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 40h); changed by a calculation with itself (xor CS::CSWorldGeomDynamicIns+435); bits 2 tested.</summary>
    [FieldOffset(0x435)]
    public byte Unk_435;

    /// <summary>Frames until the bullet of the break is made.</summary>
    [FieldOffset(0x436)]
    [Source("the break sets 2, the update counts it down and then makes the break bullet")]
    public byte BreakEffectDelay;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 1 tested; bits 2 tested.</summary>
    [FieldOffset(0x437)]
    public byte Unk_437;

    /// <summary>Not named yet. Seen: compared with Bh; set to 0.</summary>
    [FieldOffset(0x438)]
    public byte Unk_438;

    /// <summary>Collision filter of the asset.</summary>
    [FieldOffset(0x43C)]
    [Source("6C2540 works it out")]
    public int CollisionFilter;

    /// <summary>Not named yet. Seen: returned by 6C2540; passed as rdx to C6EEA0; passed as rdx to C6EAE0.</summary>
    [FieldOffset(0x440)]
    public uint Unk_440;

    /// <summary>Animation that plays or was asked for; -1 for none.</summary>
    [FieldOffset(0x444)]
    [Source("6BE990 stores the animation it starts, the default comes from the param (6C5DD0)")]
    public int AnimationId;

    /// <summary>Not named yet. Seen: address passed as rdx to 1AD6F0; address passed as rdx to 1AD400; address passed as rdx to 1ADBA0.</summary>
    [FieldOffset(0x448)]
    public uint Unk_448;

    /// <summary>How the asset moves: 0 not at all, 1 still, 2 animation, 3 animation with physics, 4 physics, 5 updated each frame like physics.</summary>
    [FieldOffset(0x44C)]
    [Source("6C24B0 sets it, the update 6C2B40 switches on it")]
    public int MoveMode;

    /// <summary>Not named yet. Seen: tested for 0; set to 2.</summary>
    [FieldOffset(0x450)]
    public uint Unk_450;

    /// <summary>Physics body of the asset.</summary>
    [FieldOffset(0x4B0)]
    [Source("6BE480 makes it from the collision of the break state")]
    public CSPhysSysIns* Physics;

    /// <summary>Not named yet. Seen: passed as r8 to B49F90 sets up or destroys CS::CSFD4LocationExternalRigidArrayModifier; passed as r8 to B46CC0 sets up or destroys CS::CSFD4LocationCarriageExternalRigidArrayModifier; set to 0.</summary>
    [FieldOffset(0x4B8)]
    public ulong Unk_4B8;

    /// <summary>Puts the pose of the physics bodies on the model.</summary>
    [FieldOffset(0x4C0)]
    [Source("set-up 6C0DC0 makes it")]
    public CSFD4LocationExternalRigidArrayModifier* RigidPoseModifier;

    /// <summary>Not named yet. Seen: set to the result of 1AC280; compared with 0; points to an object: reads its +F8 (UInt32).</summary>
    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    /// <summary>Not named yet. Seen: passed as r9 to B458B0 sets up or destroys CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier; set to 0.</summary>
    [FieldOffset(0x4D0)]
    public ulong Unk_4D0;

    /// <summary>Puts the pose of the animation on the model.</summary>
    [FieldOffset(0x4D8)]
    [Source("set-up 6C0DC0 makes it")]
    public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* AnimPoseModifier;

    /// <summary>Events of the asset's animations.</summary>
    [FieldOffset(0x4E0)]
    [Source("set-up 6C0DC0 makes it")]
    public GeomTaeAnimEvent* AnimEvents;

    /// <summary>Puts the pose saved in the map file on the model.</summary>
    [FieldOffset(0x4E8)]
    [Source("set-up 6C0DC0 makes it")]
    public CSFD4LocationMsbPartsPoseModifier* PartPoseModifier;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +1C (Float32); points to an object: reads its +0 (UInt8).</summary>
    [FieldOffset(0x4F0)]
    public ulong Unk_4F0;

    /// <summary>Is told when something touches the asset.</summary>
    [FieldOffset(0x4F8)]
    [Source("set-up 6C0DC0 makes it")]
    public GeomInsCollisionListner* CollisionListener;

    /// <summary>Not named yet. Seen: set to a new object of 38h bytes; compared with 0; passed as rcx to 6E93B0.</summary>
    [FieldOffset(0x500)]
    public CSWorldGeomDynamicIns_500* Unk_500;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; compared with 0; passed as rcx to 6E6F50.</summary>
    [FieldOffset(0x508)]
    public CSWorldGeomDynamicIns_508* Unk_508;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; compared with 0; passed as rcx to 6E79D0.</summary>
    [FieldOffset(0x510)]
    public CSWorldGeomDynamicIns_510* Unk_510;

    /// <summary>Not named yet. Seen: set to the result of 6E7570; set to the result of 6E7430; compared with 0.</summary>
    [FieldOffset(0x518)]
    public ulong Unk_518;

    /// <summary>Changes material values of the model.</summary>
    [FieldOffset(0x520)]
    [Source("6BC570 returns it")]
    public CSGeomModelParamModifierModule* ModelParamModifier;

    /// <summary>Not named yet. Seen: set to the result of 6E52F0; compared with 0; passed as rcx to 6E5480.</summary>
    [FieldOffset(0x528)]
    public ulong Unk_528;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; compared with 0; passed as rcx to 6E8420.</summary>
    [FieldOffset(0x530)]
    public CSWorldGeomDynamicIns_530* Unk_530;

    /// <summary>Not named yet. Seen: set to the result of 6E4470; compared with 0; passed as rcx to 6E4510.</summary>
    [FieldOffset(0x538)]
    public CSWorldGeomDynamicIns_538* Unk_538;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 6E8C00; passed as rcx to 6E8BF0.</summary>
    [FieldOffset(0x540)]
    public ulong Unk_540;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subss argument xmm1); subss argument xmm1; set to 0.</summary>
    [FieldOffset(0x548)]
    public ulong Unk_548;

    /// <summary>State of the asset's cloth.</summary>
    [FieldOffset(0x550)]
    [Source("constructor C4E4D0; 9F2A80 hands it to the model")]
    public CSClothState ClothState;

    /// <summary>The camera is near enough for the animation to play; there is 1 m of play.</summary>
    [FieldOffset(0x580)]
    [Source("6C3B20 compares the camera distance with the param value at +40 and only runs the animation when it is set")]
    public bool IsNearForAnimation;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); add 2; tested for 0.</summary>
    [FieldOffset(0x588)]
    public ulong Unk_588;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); passed as rcx to E1D770; add 2.</summary>
    [FieldOffset(0x590)]
    public ulong Unk_590;

    /// <summary>Not named yet. Seen: set to -1.</summary>
    [FieldOffset(0x598)]
    public uint Unk_598;

    /// <summary>Request: set the asset on fire.</summary>
    [FieldOffset(0x59C)]
    [Source("6C31C0 clears it, starts the burn effect with 693C80 and sets IsBurning")]
    public bool IsBurnStartRequested;

    /// <summary>Request: jump to the end of the burning.</summary>
    [FieldOffset(0x59D)]
    [Source("6C31C0 clears it and moves the burn effect to its end with 693D60")]
    public bool IsBurnFinishRequested;

    /// <summary>Request: put the fire out and forget it.</summary>
    [FieldOffset(0x59E)]
    [Source("6C31C0 clears it, ends the burn effect with 693D00 and clears IsBurning and IsBurnt")]
    public bool IsBurnClearRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to argument rdx; set to 0.</summary>
    [FieldOffset(0x59F)]
    public byte Unk_59F;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5A0)]
    public ushort Unk_5A0;

    /// <summary>Not named yet. Seen: set to the result of 67A3D0; compared with CS::CSWorldGeomIns+1D0; compared with 0.</summary>
    [FieldOffset(0x5A2)]
    public byte Unk_5A2;

    /// <summary>Not named yet. Seen: compared with 0; returned by 6BC650 virtual CS::CSWorldGeomDynamicIns[140]; set to argument rdx.</summary>
    [FieldOffset(0x5A8)]
    public uint Unk_5A8;
}
