using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGeomDynamicIns. An asset that can move, break, play animations or be used</summary>
[GameClass("CS::CSWorldGeomDynamicIns", Vtable = 0x38BF7D8, Size = 0x810)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x810)]
public unsafe struct CSWorldGeomDynamicIns
{
    [FieldOffset(0x0)]
    public CSWorldGeomIns Base;

    /// <summary>Health left before the asset breaks.</summary>
    [FieldOffset(0x580)]
    [Source("BDEB40 sets it, the damage calculation 1524C40 gets its address, breaking sets it to 0")]
    public short Hp;

    /// <summary>
    /// Bit 0: IsSetUp. The model, physics and animation of the asset are ready (BD7910 sets it at the end of the set-up; BD92C0 waits for it)<br/>
    /// Bit 1: IsBreakable. The asset can still be broken (BCC800 sets it for hp of 0 or more, the break clears it)<br/>
    /// Bit 3: IsInvulnerable. The asset takes no damage (EMEVD 2005[13] Set Asset Invulnerability writes it through AEB140; BCFE20 tests it)<br/>
    /// Bit 4: DisablesBreakAtFirstAppear. The asset does not break in the moment it appears (BCC800 copies isDisableBreakForFirstAppear of the asset param)<br/>
    /// Bit 6: CanBreakByPlayer. The player's craft breaks the asset by running into it (BCC800 copies isBreakByPlayerCollide; BCFE20 tests it on contact)<br/>
    /// Bit 7: CanBreakByEnemy. An enemy breaks the asset by running into it (BCC800 copies isBreakByEnemyCollide; BCFE20 tests it on contact)<br/>
    /// </summary>
    [FieldOffset(0x582)]
    public byte Flags_582;
    public readonly bool IsSetUp => (Flags_582 >> 0 & 1) != 0;
    public readonly bool IsBreakable => (Flags_582 >> 1 & 1) != 0;
    public readonly bool IsInvulnerable => (Flags_582 >> 3 & 1) != 0;
    public readonly bool DisablesBreakAtFirstAppear => (Flags_582 >> 4 & 1) != 0;
    public readonly bool CanBreakByPlayer => (Flags_582 >> 6 & 1) != 0;
    public readonly bool CanBreakByEnemy => (Flags_582 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: BreaksOnlyByChrCollision. The asset's param says that only characters running into it break it (BCC800 stores what BDEE20 reads: isBreakChrCollideOnly of the asset param (+C7, bit 0), only for assets that have hp)<br/>
    /// Bit 1: CanBreakByMapCollide. Hitting the map breaks the asset (BDEE60 reads the asset param, BCC800 stores it)<br/>
    /// Bit 2: IsBroken. The asset is broken (BD3250 sets it, BCF2F0 returns it, BCF020 repairs the asset only when it is set)<br/>
    /// Bit 3: IsPickedUp. The item on the asset was taken before the asset was loaded (inferred: BD04D0 sets it when a saved state says so before the pickup module exists)<br/>
    /// Bit 4: IsCollisionActive. The physics body is in the world (BD1CE0 adds the physics body to the world or takes it out and keeps the state here)<br/>
    /// Bit 5: IsCollisionEnabled. Events have not switched the collision of the asset off (EMEVD 2005[03] Change Asset Enable State writes it through BD12A0 and BD12C0)<br/>
    /// </summary>
    [FieldOffset(0x583)]
    public byte Flags_583;
    public readonly bool BreaksOnlyByChrCollision => (Flags_583 >> 0 & 1) != 0;
    public readonly bool CanBreakByMapCollide => (Flags_583 >> 1 & 1) != 0;
    public readonly bool IsBroken => (Flags_583 >> 2 & 1) != 0;
    public readonly bool IsPickedUp => (Flags_583 >> 3 & 1) != 0;
    public readonly bool IsCollisionActive => (Flags_583 >> 4 & 1) != 0;
    public readonly bool IsCollisionEnabled => (Flags_583 >> 5 & 1) != 0;

    /// <summary>
    /// Bit 1: PausesAnimInCutscene. The animation stops while a cutscene plays (BCC800 copies isAnimPauseOnRemoPlay of the asset param)<br/>
    /// Bit 3: IsBurning. The asset burns or has burnt (BD4F20 and BD92C0 set it with the burn effect BAE1D0)<br/>
    /// Bit 4: IsBurnt. The asset has burnt out (BD92C0 sets it when the burn effect has ended (BAE1A0); BD4F20 then does not start it again)<br/>
    /// </summary>
    [FieldOffset(0x584)]
    public byte Flags_584;
    public readonly bool PausesAnimInCutscene => (Flags_584 >> 1 & 1) != 0;
    public readonly bool IsBurning => (Flags_584 >> 3 & 1) != 0;
    public readonly bool IsBurnt => (Flags_584 >> 4 & 1) != 0;

    /// <summary>Bit 2: IsRollingObject. The asset is one of the rolling objects of the map (BCC800 sets it for assets made by the game with the flag at +273; BD6D20 then uses the physics values of the spawner of moving assets)</summary>
    [FieldOffset(0x586)]
    public byte Flags_586;
    public readonly bool IsRollingObject => (Flags_586 >> 2 & 1) != 0;

    /// <summary>Bit 4: IsBreakBlocked. A break has already been taken care of; another one is refused (BD3250 refuses the break while it is set; BCFD70 sets it when it starts its own break of the asset)</summary>
    [FieldOffset(0x587)]
    public byte Flags_587;
    public readonly bool IsBreakBlocked => (Flags_587 >> 4 & 1) != 0;

    /// <summary>How the asset moves: 0 not at all, 1 still, 2 animation, 3 animation with physics, 4 and 5 physics, 6 tilting after the break until it falls.</summary>
    [FieldOffset(0x588)]
    [Source("BD1CE0 picks the update by it, BD3250 and BD1CE0 set it")]
    public byte MoveMode;

    /// <summary>Updates left until the break effects start.</summary>
    [FieldOffset(0x589)]
    [Source("BD3250 sets it to 2, the update counts it down and then starts the break effects")]
    public byte BreakEffectDelay;

    /// <summary>Time in the break animation in seconds.</summary>
    [FieldOffset(0x58C)]
    [Source("BD94C0 adds the frame time and ends the animation when it reaches the length")]
    public float BreakAnimTime;

    /// <summary>Length of the break animation in seconds.</summary>
    [FieldOffset(0x590)]
    [Source("BD3250 and BD1CE0 store the length that 3BF3D0 reads from the animation file")]
    public float BreakAnimLength;

    /// <summary>Which of the break animations plays.</summary>
    [FieldOffset(0x594)]
    [Source("BD3250 stores it with the break animation")]
    public int BreakAnimIndex;

    /// <summary>Number of the break animation in its file; -1 for none.</summary>
    [FieldOffset(0x598)]
    [Source("BD3250 works out 10000000 plus BreakAnimIndex, times 100, plus the animation number; BD94C0 stores -1 at the end")]
    public int BreakAnimFileId;

    /// <summary>Collision filter of the moving bodies.</summary>
    [FieldOffset(0x59C)]
    [Source("BD8990 and BCFAB0 hand it to the physics body (14A4F90) for bodies that move")]
    public int CollisionFilter;

    /// <summary>Collision filter of the fixed bodies.</summary>
    [FieldOffset(0x5A0)]
    [Source("BD8990 and BCFAB0 hand it to the physics body (14A4F90) for bodies that stand still or follow the animation")]
    public int FixedCollisionFilter;

    /// <summary>Animation that was asked for last.</summary>
    [FieldOffset(0x5A4)]
    [Source("BD1460 and BD0650 set it; BDECB0 gives the first value")]
    public int AnimationId;

    /// <summary>The animation that plays.</summary>
    [FieldOffset(0x5AC)]
    [Source("BD1460 stores the handle of the playing animation")]
    public int AnimationHandle;

    /// <summary>Time in the running animation in seconds.</summary>
    [FieldOffset(0x5B0)]
    [Source("BDA3C0 stores the time of the player here")]
    public float AnimationTime;

    /// <summary>Not named yet. Seen: xor -1.</summary>
    [FieldOffset(0x5B8)]
    public uint Unk_5B8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x5BC)]
    public uint Unk_5BC;

    /// <summary>Direction of the blow that broke the asset.</summary>
    [FieldOffset(0x5C0)]
    [Source("BD3250 stores it for the pieces and the falling")]
    public Vector3 BreakDirection;

    /// <summary>Not named yet. Seen: passed as xmm2 to BD2C20; mulss 0.3f; mulss 0.1f.</summary>
    [FieldOffset(0x5CC)]
    public float Unk_5CC;

    /// <summary>Request: let the broken pieces fall by physics.</summary>
    [FieldOffset(0x5D0)]
    [Source("BD1CE0 sets it when FallTime is over or no animation is left for the next break step, then switches MoveMode to physics and clears it")]
    public bool IsFallRequested;

    /// <summary>Request: go one break step further.</summary>
    [FieldOffset(0x5D1)]
    [Source("BD0C40 sets it, BD1CE0 then moves the asset to its next break step")]
    public bool IsNextBreakStepRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5D2)]
    public byte Unk_5D2;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5D4)]
    public byte Unk_5D4;

    /// <summary>Bit 0: IsBreakRequested. Request: break the asset (C01020 works the requests off and calls the break BCE990 for it)</summary>
    [FieldOffset(0x5D8)]
    public byte Flags_5D8;
    public readonly bool IsBreakRequested => (Flags_5D8 >> 0 & 1) != 0;

    /// <summary>Where the requested blow lands.</summary>
    [FieldOffset(0x5DC)]
    [Source("the break request keeps it next to its flag; C01020 hands it over")]
    public Vector3 BreakRequestPosition;

    /// <summary>Physics body of the asset.</summary>
    [FieldOffset(0x630)]
    [Source("BD6D20 makes it from the collision of the break state (149DC20)")]
    public CSPhysSysIns* Physics;

    /// <summary>Second physics body, from the asset's other collision file.</summary>
    [FieldOffset(0x638)]
    [Source("BD6980 makes it from the collision resource (+A8)")]
    public CSPhysSysIns* SecondPhysics;

    /// <summary>Which bone of the model each physics body moves.</summary>
    [FieldOffset(0x640)]
    [Source("BD6980 and BD6D20 take it from the collision resource (+B0)")]
    public nint PhysicsBoneMap;

    /// <summary>Puts the pose of the physics bodies on the model.</summary>
    [FieldOffset(0x648)]
    [Source("12F3A90 makes it on the model's pose")]
    public CSFD4LocationExternalRigidArrayModifier* RigidPoseModifier;

    /// <summary>The pose of the model itself.</summary>
    [FieldOffset(0x650)]
    [Source("BD7910 takes it from the model instance (10F6670)")]
    public nint ModelPoseModifier;

    /// <summary>Plays the animations of the asset.</summary>
    [FieldOffset(0x658)]
    [Source("BD7910 makes it with 39E650, 39D7B0 frees it")]
    public nint AnimationPlayer;

    /// <summary>Which bone of the model each animation track moves.</summary>
    [FieldOffset(0x660)]
    [Source("BD7910 makes it with the animation player")]
    public nint AnimationBoneMap;

    /// <summary>Puts the pose of the animation on the model.</summary>
    [FieldOffset(0x668)]
    [Source("BD7910 makes it with 12E4EC0, the maker used for the animation pose of characters too")]
    public nint AnimPoseModifier;

    /// <summary>Runs the events of the animation file.</summary>
    [FieldOffset(0x670)]
    [Source("BD7910 makes it with C010C0; it runs GeomTaeAnimEvent")]
    public nint AnimEvents;

    /// <summary>Puts a pose stored in the map file on the model.</summary>
    [FieldOffset(0x678)]
    [Source("BD7910 makes it with 12FA310 from the pose data of the map part")]
    public nint PartPoseModifier;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x680)]
    public ulong Unk_680;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x688)]
    public ulong Unk_688;

    [FieldOffset(0x690)]
    public float Unk_690;

    [FieldOffset(0x694)]
    public float Unk_694;

    [FieldOffset(0x698)]
    public float Unk_698;

    [FieldOffset(0x69C)]
    public float Unk_69C;

    [FieldOffset(0x6A0)]
    public float Unk_6A0;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomDynamicIns+6A8; passed as xmm1 to 16D0970.</summary>
    [FieldOffset(0x6A4)]
    public float Unk_6A4;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomDynamicIns+6A4; passed as xmm2 to 16D0970.</summary>
    [FieldOffset(0x6A8)]
    public float Unk_6A8;

    /// <summary>Not named yet. Seen: passed as xmm1 to 12F2C60.</summary>
    [FieldOffset(0x6B4)]
    public float Unk_6B4;

    /// <summary>Not named yet. Seen: passed as xmm0 to 12F2C60.</summary>
    [FieldOffset(0x6B8)]
    public float Unk_6B8;

    /// <summary>Not named yet. Seen: copied to CS::CSWorldGeomDynamicIns+6E4; passed as xmm0 to 51AD00.</summary>
    [FieldOffset(0x6BC)]
    public float Unk_6BC;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B5223E.</summary>
    [FieldOffset(0x6C0)]
    public ulong Unk_6C0;

    /// <summary>Not named yet. Seen: used in sub with CS::CSWorldGeomDynamicIns+6D8; tested for 0; set to 0.</summary>
    [FieldOffset(0x6C8)]
    public ulong Unk_6C8;

    /// <summary>Not named yet. Seen: sub CS::CSWorldGeomDynamicIns+6C8; set to 0.</summary>
    [FieldOffset(0x6D8)]
    public ulong Unk_6D8;

    /// <summary>Not named yet. Seen: and FFFFFFh.</summary>
    [FieldOffset(0x6E0)]
    public uint Unk_6E0;

    /// <summary>Not named yet. Seen: set to a new object of C0h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSWorldGeomDynamicIns+6E8.</summary>
    [FieldOffset(0x6E8)]
    public CSWorldGeomDynamicIns_6E8* Unk_6E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); points to an object: reads its +4 (UInt32); points to an object: reads its +8 (Float32).</summary>
    [FieldOffset(0x6F0)]
    public ulong Unk_6F0;

    /// <summary>Is told about the contacts of the physics body.</summary>
    [FieldOffset(0x6F8)]
    [Source("BD6D20 makes it with BFFC20 for the physics body")]
    public nint CollisionListener;

    /// <summary>Pose of the physics bodies, kept while the collision is loaded again.</summary>
    [FieldOffset(0x700)]
    [Source("BD5C40 fills it before the collision goes, BD5DB0 puts it back and frees it")]
    public nint SavedPhysicsPose;

    /// <summary>Moves the asset in the wind.</summary>
    [FieldOffset(0x708)]
    [Source("BD7910 makes it with C0DEF0 from windEffectType and windEffectRate of the asset param; there are two sets, for the whole and the broken asset")]
    public nint WindEffect;

    /// <summary>Keeps characters from walking through the asset by blocking the navmesh.</summary>
    [FieldOffset(0x710)]
    [Source("BD7910 makes it with C0BB00 when the model has dummy point 140; C0BB50 updates it with the shape of those points in the navmesh manager")]
    public nint NavmeshObstacle;

    /// <summary>Removes the asset when its time is over.</summary>
    [FieldOffset(0x718)]
    [Source("BD7910 makes it with C0D170 from the life time and the fade out time (BDE030, BDDC30: the asset's own values or those of its param), only for assets made by the game")]
    public nint LifeTimer;

    /// <summary>Fades the pieces out some time after the break.</summary>
    [FieldOffset(0x720)]
    [Source("BD7910 makes it with C0C4B0 from FragmentInvisibleWaitTime and FragmentInvisibleTime of the asset param")]
    public nint FragmentFade;

    /// <summary>Material values changed from outside.</summary>
    [FieldOffset(0x728)]
    [Source("BCF3A0 returns it and makes it with C0D2F0 (CSGeomModelParamModifierModule) when it is missing")]
    public nint ModelParamModifier;

    /// <summary>Not named yet. Seen: set to the result of C0A8D0; compared with 0; passed as rcx to C0A8D0.</summary>
    [FieldOffset(0x730)]
    public ulong Unk_730;

    /// <summary>Item that can be picked up from the asset.</summary>
    [FieldOffset(0x738)]
    [Source("BD7910 makes it with C0D9A0 when pickUpActionButtonParamId and pickUpItemLotParamId are set (BDF010); C0DA50 switches it")]
    public nint PickUp;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subss argument xmm1); subss argument xmm1.</summary>
    [FieldOffset(0x740)]
    public float Unk_740;

    /// <summary>Seconds until the broken pieces stop moving.</summary>
    [FieldOffset(0x744)]
    [Source("BDA960 counts it down and then stops the physics; inferred: filled from breakStopTime of the asset param")]
    public float BreakStopTime;

    /// <summary>Not named yet. Seen: passed as r8 to BE1E10; passed as rdx to BE3D00.</summary>
    [FieldOffset(0x748)]
    public uint Unk_748;

    /// <summary>Not named yet. Seen: mulss 0.33f.</summary>
    [FieldOffset(0x74C)]
    public float Unk_74C;

    /// <summary>Not named yet. Seen: mulss 0.0175f.</summary>
    [FieldOffset(0x750)]
    public float Unk_750;

    /// <summary>Not named yet. Seen: passed as xmm0 to 149C5D0.</summary>
    [FieldOffset(0x754)]
    public float Unk_754;

    /// <summary>State of the cloth simulation.</summary>
    [FieldOffset(0x758)]
    [Source("BCC800 calls 1457C60 on it")]
    public CSClothState ClothState;

    /// <summary>The camera is near enough for the animation and the cloth to run.</summary>
    [FieldOffset(0x788)]
    [Source("BDA780 compares the camera distance with clothUpdateDist (+40 in the param) and has 1 m of play")]
    public bool IsNearForAnimation;

    /// <summary>Not named yet. Seen: compared with -1; passed as rdx to BCFAB0; set through BCFAB0 to CS::CSWorldGeomDynamicIns+790, by BCFBB0 virtual CS::CSWorldGeomDynamicIns[110].</summary>
    [FieldOffset(0x790)]
    public ulong Unk_790;

    /// <summary>Not named yet. Seen: passed as r8 to BCFAB0; set through BCFAB0 to argument r8, by AEB280; set to argument r8.</summary>
    [FieldOffset(0x798)]
    public uint Unk_798;

    /// <summary>Not named yet. Seen: passed as r9 to BCFAB0; set through BCFAB0 to argument r9, by AEB280; set to argument r9.</summary>
    [FieldOffset(0x79C)]
    public byte Unk_79C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); tested for 0.</summary>
    [FieldOffset(0x7A0)]
    public ulong Unk_7A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); passed as rcx to 29233D0; add 2.</summary>
    [FieldOffset(0x7A8)]
    public ulong Unk_7A8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x7B0)]
    public nint DLNonCopyable;

    /// <summary>Request: set the asset on fire.</summary>
    [FieldOffset(0x7E0)]
    [Source("BD92C0 clears it, starts the burn effect with BAE1D0 and sets IsBurning")]
    public bool IsBurnStartRequested;

    /// <summary>Request: jump to the end of the burning.</summary>
    [FieldOffset(0x7E1)]
    [Source("BD92C0 clears it and moves the burn effect to its end with BAE2D0")]
    public bool IsBurnFinishRequested;

    /// <summary>Request: put the fire out and forget it.</summary>
    [FieldOffset(0x7E2)]
    [Source("BD92C0 clears it, ends the burn effect with BAE260 and clears IsBurning and IsBurnt")]
    public bool IsBurnClearRequested;

    /// <summary>Seconds since the break; when the time is over, the pieces fall freely.</summary>
    [FieldOffset(0x7E4)]
    [Source("BD1CE0 counts it up while the asset is broken and does not move by physics yet, and compares it with the time in the asset manager (+2A8)")]
    public float FallTime;

    /// <summary>The asset floats after its break even when its param does not say so.</summary>
    [FieldOffset(0x7F8)]
    [Source("BD6D20 lets the broken asset float (BD2E10) when it or isEnableBuoyancyActionBroken of the param is set; only the constructor was seen writing it, with 0")]
    public bool IsBrokenBuoyancyForced;
}
