using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomDynamicIns. An asset that can move, break, play animations or be used</summary>
[GameClass("CS::CSWorldGeomDynamicIns", Vtable = 0x2C33520, Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct CSWorldGeomDynamicIns
{
    [FieldOffset(0x0)]
    public CSWorldGeomIns Base;

    /// <summary>Hit points left; the asset breaks at 0.</summary>
    [FieldOffset(0x440)]
    [Source("constructor 6F4770 and restore 6FC560 copy the param's hp (700130), the break 6F9650 sets 0")]
    public short Hp;

    /// <summary>
    /// Bit 2: IsBreakable. The asset can still be broken (6FC560 sets it for assets with hp of 0 or more; 6FB080 needs it for a break, the break 6F9650 clears it)<br/>
    /// Bit 3: IsInvulnerable. The asset takes no damage (EMEVD 2005[13] Set Asset Invulnerability writes it through 5F8FA0)<br/>
    /// Bit 5: CanBreakByPlayer. A player who runs into the asset breaks it (6F4770 and 6FC560 copy isBreakByPlayerCollide)<br/>
    /// Bit 6: CanBreakByEnemy. An enemy that runs into the asset breaks it (6F4770 and 6FC560 copy isBreakByEnemyCollide)<br/>
    /// Bit 7: CanBreakByHugeEnemy. A huge enemy that runs into the asset breaks it (6F4770 and 6FC560 copy isBreakByHugeenemyCollide)<br/>
    /// </summary>
    [FieldOffset(0x442)]
    public byte Flags_442;
    public readonly bool IsBreakable => (Flags_442 >> 2 & 1) != 0;
    public readonly bool IsInvulnerable => (Flags_442 >> 3 & 1) != 0;
    public readonly bool CanBreakByPlayer => (Flags_442 >> 5 & 1) != 0;
    public readonly bool CanBreakByEnemy => (Flags_442 >> 6 & 1) != 0;
    public readonly bool CanBreakByHugeEnemy => (Flags_442 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsBroken. The asset is broken (break 6F9650 sets it, restore 6FC560 clears it, 6F60D0 only restores with it)<br/>
    /// Bit 1: IsBreakRequested. The asset breaks on its next update (the break request 6FB080 sets it, the update 6FCBC0 then breaks the asset)<br/>
    /// Bit 2: IsCollisionActive. The collision is in the physics world (6FCBC0 takes it over from IsCollisionEnabled and adds the body to the physics world or takes it out)<br/>
    /// Bit 3: IsCollisionEnabled. The collision should be on (EMEVD 2005[03] Change Asset Enable State ends in 6F85F0, which writes it)<br/>
    /// </summary>
    [FieldOffset(0x443)]
    public byte Flags_443;
    public readonly bool IsBroken => (Flags_443 >> 0 & 1) != 0;
    public readonly bool IsBreakRequested => (Flags_443 >> 1 & 1) != 0;
    public readonly bool IsCollisionActive => (Flags_443 >> 2 & 1) != 0;
    public readonly bool IsCollisionEnabled => (Flags_443 >> 3 & 1) != 0;

    /// <summary>
    /// Bit 1: IsBurning. The asset is on fire (6FD340 sets it on IsBurnStartRequested and clears it on IsBurnClearRequested)<br/>
    /// Bit 2: IsBurnt. The asset has burnt out (6FD340 does not light the asset again while it is set)<br/>
    /// </summary>
    [FieldOffset(0x444)]
    public byte Flags_444;
    public readonly bool IsBurning => (Flags_444 >> 1 & 1) != 0;
    public readonly bool IsBurnt => (Flags_444 >> 2 & 1) != 0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or a calculation with argument rdx); changed by a calculation with itself (or 20h); changed by a calculation with itself (and CFh).</summary>
    [FieldOffset(0x445)]
    public byte Unk_445;

    /// <summary>Frames until the bullet of the break is made.</summary>
    [FieldOffset(0x446)]
    [Source("the break 6F9650 sets 2, the update 6FCBC0 counts it down")]
    public byte BreakEffectDelay;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 1 tested; bits 2 tested.</summary>
    [FieldOffset(0x447)]
    public byte Unk_447;

    /// <summary>Not named yet. Seen: compared with Bh; set to 0.</summary>
    [FieldOffset(0x448)]
    public byte Unk_448;

    /// <summary>Collision filter of the asset.</summary>
    [FieldOffset(0x44C)]
    [Source("6FC900 works it out, 6FB1A0 gives it to the physics body (DA9110)")]
    public int CollisionFilter;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and FC0003FFh); changed by a calculation with itself (or a calculation with the result of 6FF730); set to the result of 6FF510.</summary>
    [FieldOffset(0x450)]
    public uint Unk_450;

    /// <summary>Animation that plays or was asked for; -1 for none.</summary>
    [FieldOffset(0x454)]
    [Source("6F7E10 stores the animation it is given, the default comes from the param (700340)")]
    public int AnimationId;

    /// <summary>Not named yet. Seen: address passed as rdx to 17AE30; address passed as rdx to 17AB40; address passed as rdx to 17B1E0.</summary>
    [FieldOffset(0x458)]
    public uint Unk_458;

    /// <summary>How the asset moves: 0 not at all, 1 still, 2 animation, 3 animation with physics, 4 physics, 5 updated each frame like physics.</summary>
    [FieldOffset(0x45C)]
    [Source("6F8770 and 6F92E0 set it, 6FCBC0 switches on it")]
    public int MoveMode;

    /// <summary>Not named yet. Seen: tested for 0; set to 2.</summary>
    [FieldOffset(0x460)]
    public uint Unk_460;

    /// <summary>Not named yet. Seen: set to BF800000h.</summary>
    [FieldOffset(0x464)]
    public float Unk_464;

    /// <summary>Physics body of the asset.</summary>
    [FieldOffset(0x4C0)]
    [Source("6FCBC0 adds it to the physics world and takes it out")]
    public CSPhysSysIns* Physics;

    /// <summary>Not named yet. Seen: passed as r8 to C87B30 sets up or destroys CS::CSFD4LocationExternalRigidArrayModifier; passed as r8 to C844A0 sets up or destroys CS::CSFD4LocationCarriageExternalRigidArrayModifier; set to 0.</summary>
    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    /// <summary>Puts the pose of the physics bodies on the model.</summary>
    [FieldOffset(0x4D0)]
    [Source("set-up 6FB1A0 makes it")]
    public CSFD4LocationExternalRigidArrayModifier* RigidPoseModifier;

    /// <summary>Not named yet. Seen: set to the result of 179790; compared with 0; points to an object: reads its +D8 (UInt32).</summary>
    [FieldOffset(0x4D8)]
    public ulong Unk_4D8;

    /// <summary>Not named yet. Seen: passed as r9 to C82A90 sets up or destroys CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier; set to 0.</summary>
    [FieldOffset(0x4E0)]
    public ulong Unk_4E0;

    /// <summary>Puts the pose of the animation on the model.</summary>
    [FieldOffset(0x4E8)]
    [Source("set-up 6FB1A0 makes it")]
    public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* AnimPoseModifier;

    /// <summary>Events of the asset's animations.</summary>
    [FieldOffset(0x4F0)]
    [Source("set-up 6FB1A0 makes it")]
    public GeomTaeAnimEvent* AnimEvents;

    /// <summary>Puts the pose saved in the map file on the model.</summary>
    [FieldOffset(0x4F8)]
    [Source("set-up 6FB1A0 makes it")]
    public CSFD4LocationMsbPartsPoseModifier* PartPoseModifier;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt8); points to an object: reads its +4 (UInt32).</summary>
    [FieldOffset(0x500)]
    public ulong Unk_500;

    /// <summary>Is told when something touches the asset.</summary>
    [FieldOffset(0x508)]
    [Source("the update 6FCBC0 runs it (71B410)")]
    public GeomInsCollisionListner* CollisionListener;

    /// <summary>Not named yet. Seen: set to the result of 7250B0; compared with 0; passed as rcx to F8B630.</summary>
    [FieldOffset(0x510)]
    public CSWorldGeomDynamicIns_510* Unk_510;

    /// <summary>Not named yet. Seen: set to the result of 722F50; compared with 0; passed as rcx to 722FA0.</summary>
    [FieldOffset(0x518)]
    public CSWorldGeomDynamicIns_518* Unk_518;

    /// <summary>Not named yet. Seen: set to the result of 7238A0; compared with 0; passed as rcx to 723960.</summary>
    [FieldOffset(0x520)]
    public CSWorldGeomDynamicIns_520* Unk_520;

    /// <summary>Not named yet. Seen: set to the result of 723500; set to the result of 7233D0; compared with 0.</summary>
    [FieldOffset(0x528)]
    public ulong Unk_528;

    /// <summary>Changes material values of the model.</summary>
    [FieldOffset(0x530)]
    [Source("the update 6FCBC0 runs it (723D80)")]
    public CSGeomModelParamModifierModule* ModelParamModifier;

    /// <summary>Not named yet. Seen: set to the result of 721050; compared with 0; passed as rcx to F8B630.</summary>
    [FieldOffset(0x538)]
    public ulong Unk_538;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; compared with 0; passed as rcx to 7243B0.</summary>
    [FieldOffset(0x540)]
    public CSWorldGeomDynamicIns_540* Unk_540;

    /// <summary>Not named yet. Seen: set to the result of 7201E0; compared with 0; passed as rcx to 720320.</summary>
    [FieldOffset(0x548)]
    public CSWorldGeomDynamicIns_548* Unk_548;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 724AF0; passed as rcx to 724AE0.</summary>
    [FieldOffset(0x550)]
    public ulong Unk_550;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subss argument xmm1); subss argument xmm1; set to 0.</summary>
    [FieldOffset(0x558)]
    public ulong Unk_558;

    /// <summary>State of the asset's cloth.</summary>
    [FieldOffset(0x560)]
    [Source("constructor 6F4770 makes it in place")]
    public CSClothState ClothState;

    /// <summary>The camera is near enough for the animation to play; there is 1 m of play.</summary>
    [FieldOffset(0x590)]
    [Source("6FCBC0 compares the camera distance and only runs the animation when it is set")]
    public bool IsNearForAnimation;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); add 2; tested for 0.</summary>
    [FieldOffset(0x598)]
    public ulong Unk_598;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); passed as rcx to F61390; add 2.</summary>
    [FieldOffset(0x5A0)]
    public ulong Unk_5A0;

    /// <summary>Not named yet. Seen: set to -1.</summary>
    [FieldOffset(0x5A8)]
    public uint Unk_5A8;

    /// <summary>Request: set the asset on fire.</summary>
    [FieldOffset(0x5AC)]
    [Source("6FD340 clears it, starts the burn effect and sets IsBurning")]
    public bool IsBurnStartRequested;

    /// <summary>Request: jump to the end of the burning.</summary>
    [FieldOffset(0x5AD)]
    [Source("6FD340 clears it and moves the burn effect to its end")]
    public bool IsBurnFinishRequested;

    /// <summary>Request: put the fire out and forget it.</summary>
    [FieldOffset(0x5AE)]
    [Source("6FD340 clears it, ends the burn effect and clears IsBurning and IsBurnt")]
    public bool IsBurnClearRequested;

    /// <summary>Not named yet. Seen: set to the result of 1F9985E; set to a calculation with a calculation with argument rdx; compared with 0.</summary>
    [FieldOffset(0x5AF)]
    public byte Unk_5AF;

    /// <summary>Not named yet. Seen: set to CS::GameMan+E14 UseReducedMapLoad; compared with CS::CSWorldGeomIns+1D8; compared with 0.</summary>
    [FieldOffset(0x5B2)]
    public byte Unk_5B2;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x5B4)]
    public uint Unk_5B4;

    /// <summary>Not named yet. Seen: set to a calculation with argument rdx; compared with 0; returned by 6F6600 virtual CS::CSWorldGeomDynamicIns[138].</summary>
    [FieldOffset(0x5B8)]
    public uint Unk_5B8;
}
