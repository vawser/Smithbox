using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ObjIns. One object of a map block: anything with an o model name, such as furniture, doors, levers and breakable things</summary>
[GameClass("NS_SPRJ::ObjIns", Vtable = 0x29E8278, Size = 0x3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct ObjIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>The object's entry in the update list of its map block.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 872B40 stores its argument here and writes itself into +8 of it; 882500 queues it")]
    public ObjUpdateSlot* UpdateSlot;

    /// <summary>What is fixed about the object: its ObjectParam row and its part in the map file.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 872B40 stores its argument; the getters 870470 to 871190 read the param row and the map part through it")]
    public ObjInfo* Info;

    /// <summary>Loads the files of the object's model.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 872B40 builds it here with 884E50")]
    public ObjRes Resource;

    /// <summary>Link to the event scripts; null when the object has no entity ID.</summary>
    [FieldOffset(0x118)]
    [Source("87CCA0 makes it when the part has an entity ID or group")]
    public EventObjEntity* EventEntity;

    /// <summary>0 not loaded, 2 loaded but not in use, 4 in use; 1, 3 and 5 are steps between them.</summary>
    [FieldOffset(0x120)]
    [Source("87FD00 runs one step for each value until it is the wanted state")]
    public sbyte LoadState;

    /// <summary>State the object is to be brought to, with the values of LoadState.</summary>
    [FieldOffset(0x121)]
    [Source("874A10 sets 0, 2 or 4; the steps of 87FD00 lead LoadState to it")]
    public sbyte WantedLoadState;

    /// <summary>The object is to be deleted. Only for objects the game made itself.</summary>
    [FieldOffset(0x122)]
    [Source("874A10 sets it for an object that is not from the map file; 8778A0 then reports the object as ready to delete")]
    public bool IsRemoveRequested;

    /// <summary>Hit points left; negative for an object that can't break.</summary>
    [FieldOffset(0x124)]
    [Source("757740 returns it for the HP conditions of event scripts; copied from ObjectParam.hp (870950), set to 0 by the break 87D410; debug text HP")]
    public short Hp;

    /// <summary>
    /// Bit 5: IsBreakable. The object can still be broken (set when ObjectParam.hp is 0 or more (872B40), cleared and tested by the break 87D410)<br/>
    /// Bit 6: IsInvulnerable. The object can't be broken (757CC0 sets it for EMEVD 2005[13] Set Object Invulnerability; 87D410 does not break the object while it is set)<br/>
    /// Bit 7: IsBreakDisabledAtStart. isDisableBreakForFirstAppear of the param row (872B40 copies ObjectParam.isDisableBreakForFirstAppear)<br/>
    /// </summary>
    [FieldOffset(0x126)]
    public byte Flags_126;
    public readonly bool IsBreakable => (Flags_126 >> 5 & 1) != 0;
    public readonly bool IsInvulnerable => (Flags_126 >> 6 & 1) != 0;
    public readonly bool IsBreakDisabledAtStart => (Flags_126 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsBreakableByPlayerCollide. The player breaks the object by walking into it (872B40 copies ObjectParam.isBreakByPlayerCollide; debug text IsBreakableByPlayerCollide)<br/>
    /// Bit 1: IsBreakableByEnemyCollide. Enemies break the object by walking into it (872B40 copies ObjectParam.isBreakByEnemyCollide)<br/>
    /// Bit 2: IsBroken. The object is broken (87A520 sets it at the end of a break, 8762B0 (event restoration) clears it, 877860 returns it to event scripts)<br/>
    /// Bit 7: IsVisibleForDebug. Debug menu switch for drawing the object (87BD90 prints it as IsVisibleForDebug)<br/>
    /// </summary>
    [FieldOffset(0x127)]
    public byte Flags_127;
    public readonly bool IsBreakableByPlayerCollide => (Flags_127 >> 0 & 1) != 0;
    public readonly bool IsBreakableByEnemyCollide => (Flags_127 >> 1 & 1) != 0;
    public readonly bool IsBroken => (Flags_127 >> 2 & 1) != 0;
    public readonly bool IsVisibleForDebug => (Flags_127 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsCollisionActive. The collision of the object is in the world (879A30 takes over the wanted flag and adds the physics body to the Havok world or removes it)<br/>
    /// Bit 1: IsCollisionWanted. The collision of the object should be in the world (879A30 compares it with the active flag every update)<br/>
    /// Bit 2: IsAnimationPlaying. An animation was started and has not ended (878D50 sets it when an animation starts, 8777F0 returns it for the playing test)<br/>
    /// Bit 6: IsAnimationPausedInCutscenes. isAnimPauseOnRemoPlay of the param row (872B40 copies ObjectParam.isAnimPauseOnRemoPlay; 879A30 then skips the animation while a cutscene runs)<br/>
    /// </summary>
    [FieldOffset(0x128)]
    public byte Flags_128;
    public readonly bool IsCollisionActive => (Flags_128 >> 0 & 1) != 0;
    public readonly bool IsCollisionWanted => (Flags_128 >> 1 & 1) != 0;
    public readonly bool IsAnimationPlaying => (Flags_128 >> 2 & 1) != 0;
    public readonly bool IsAnimationPausedInCutscenes => (Flags_128 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: IsBurning. The object is on fire (875CB0 sets it when it starts the fire; 8767C0 returns the burn rate while it is set)<br/>
    /// Bit 1: IsBurnt. The object has burnt out (8767C0 returns a burn rate of 1 while it is set, and 875CB0 then does not light the object again)<br/>
    /// Bit 4: AreActionEdgesActive. The object's action edges (places to grab, hang and hug) are registered (879A30 takes over the wanted flag and then registers the action edges (87B440) or removes them (87C500))<br/>
    /// Bit 5: AreActionEdgesWanted. The object's action edges should be registered (879A30 compares it with the active flag; the break 87D410 clears it)<br/>
    /// </summary>
    [FieldOffset(0x129)]
    public byte Flags_129;
    public readonly bool IsBurning => (Flags_129 >> 0 & 1) != 0;
    public readonly bool IsBurnt => (Flags_129 >> 1 & 1) != 0;
    public readonly bool AreActionEdgesActive => (Flags_129 >> 4 & 1) != 0;
    public readonly bool AreActionEdgesWanted => (Flags_129 >> 5 & 1) != 0;

    /// <summary>Bit 0: KeepsOldModelUntilStill. The broken pieces use a physics model of their own until they lie still (87D410 sets it from the break request; 87D530 then uses the fourth physics model, and 87FB90 clears it and swaps the model when breakStopTime is over)</summary>
    [FieldOffset(0x12A)]
    public byte Flags_12A;
    public readonly bool KeepsOldModelUntilStill => (Flags_12A >> 0 & 1) != 0;

    /// <summary>The break effect is to be placed at the object in the next update.</summary>
    [FieldOffset(0x12B)]
    [Source("87A520 and 877A80 set it when the object breaks; 87F0F0 clears it and updates the place of the break effect (its class is named _ObjBreakEffectLocation...)")]
    public bool IsBreakEffectRequested;

    /// <summary>Havok collision filter of the bodies that move freely.</summary>
    [FieldOffset(0x130)]
    [Source("872B40 takes it from a table by ObjectParam.collisionType; 949FB0 gives it to bodies that are neither fixed nor moved by an animation")]
    public uint DynamicCollisionFilter;

    /// <summary>Havok collision filter of the bodies the physics does not move.</summary>
    [FieldOffset(0x134)]
    [Source("872B40 takes it from a second table by ObjectParam.collisionType; 949FB0 gives it to bodies that are fixed or moved by an animation")]
    public uint StaticCollisionFilter;

    /// <summary>Animation the object plays or played last; -1 for none.</summary>
    [FieldOffset(0x138)]
    [Source("8777F0 compares it with the asked animation; debug text AnimId")]
    public int CurrentAnimationId;

    /// <summary>Handle of the running animation; -1 for none.</summary>
    [FieldOffset(0x13C)]
    [Source("878D50 stores the result of the play call here, 987BD0 asks with it whether the animation still runs")]
    public int AnimationPlayHandle;

    /// <summary>Fires, bullets and SFX attached to the object.</summary>
    [FieldOffset(0x140)]
    [Source("constructor 872B40 builds it with 926B10")]
    public ObjAttachSys_ObjIns AttachedEffects;

    /// <summary>How the object moves: 0 not at all (None), 1 fixed (Fix), 2 by animation (Keyframe), 3 by animation with physics (KeyframeRigid), 4 by physics (Physics), 5 as broken pieces (Debris).</summary>
    [FieldOffset(0x188)]
    [Source("87BD90 prints it as objBehaveType with the names 88A790 takes from a table")]
    public int MoveMode;

    /// <summary>Updates left in which the pose is sent to the model although nothing moved.</summary>
    [FieldOffset(0x190)]
    [Source("87D530 sets it to 2, 879A30 counts it down and asks for a pose update each time")]
    public int ForcedPoseUpdateCount;

    /// <summary>Breaks, fires and hits asked for since the last update.</summary>
    [FieldOffset(0x194)]
    [Source("872B40 sets it up, 866800 carries the requests out once per update")]
    public ObjRequests Requests;

    /// <summary>Loaded files of the model with its broken versions.</summary>
    [FieldOffset(0x1B8)]
    [Source("87D530 takes the model, physics and animation of the wanted broken state from its tables")]
    public nint ModelResource;

    /// <summary>Position and rotation in the world as three rows of four, without Scale; the fourth number of each row is the position.</summary>
    [FieldOffset(0x1C0)]
    [Source("878010 copies three rows of four from its argument; 870700 fills it from position and rotation of the map part (10A7A90); 878010 multiplies with Scale apart from it")]
    public fixed float Transform[12];

    /// <summary>The drawn model; null when the model is not loaded.</summary>
    [FieldOffset(0x1F0)]
    [Source("87D530 makes it with E8AB60")]
    public SprjObjModelIns* Model;

    /// <summary>Physics bodies of the object; null when it has none.</summary>
    [FieldOffset(0x1F8)]
    [Source("87D530 makes it with 946470")]
    public FrpgPhysSysIns* Physics;

    /// <summary>Table that says which physics body moves which bone.</summary>
    [FieldOffset(0x200)]
    [Source("87D530 takes it from the model resource by broken state and gives it to RigidPoseModifier")]
    public nint RigidBodyBoneTable;

    /// <summary>Puts the pose of the physics bodies on the model.</summary>
    [FieldOffset(0x208)]
    [Source("87D530 makes it with F31EC0; assertion m_rigidArrayModifier")]
    public SprjFD4LocationExternalRigidArrayModifier* RigidPoseModifier;

    /// <summary>Plays the object's animations; null when it has none.</summary>
    [FieldOffset(0x210)]
    [Source("87D530 makes it with 985F20; 987D60 plays an animation on it, debug menu text Animation")]
    public nint Animation;

    /// <summary>Table that says which animated bone moves which bone of the model.</summary>
    [FieldOffset(0x218)]
    [Source("87D530 takes it from the model resource by broken state and gives it to AnimPoseModifier")]
    public nint AnimationBoneTable;

    /// <summary>Puts the pose of the animation on the model.</summary>
    [FieldOffset(0x220)]
    [Source("87D530 makes it with F31240; assertion m_animPose")]
    public SprjFD4LocationAnimSkeletonToMdlObjIdxModifier* AnimPoseModifier;

    /// <summary>Runs the events (SFX, sounds) of the object's animations.</summary>
    [FieldOffset(0x228)]
    [Source("87D530 makes it with 873190")]
    public ObjTaeAnimEvent* AnimEvents;

    /// <summary>Puts the pose saved in the map file on the model.</summary>
    [FieldOffset(0x230)]
    [Source("87D530 makes it with F34FA0 when the map part has a pose and the object has no animation")]
    public SprjFD4LocationMsbPartsPoseModifier* PartPoseModifier;

    /// <summary>Keeps the object's animation alike between players; null for most objects.</summary>
    [FieldOffset(0x238)]
    [Source("87C590 draws it under the menu name ObjAnimNetSync; 878D50 passes every new animation to it")]
    public ObjAnimNetSync* AnimationNetSync;

    /// <summary>ID of the player the object belongs to; 0 for map objects.</summary>
    [FieldOffset(0x240)]
    [Source("87BD90 prints it as Onwer Player ID")]
    public int OwnerPlayerId;

    /// <summary>Where the broken pieces lie: broken state, number of bodies, then their poses. Null while the object is whole.</summary>
    [FieldOffset(0x250)]
    [Source("87ECA0 fills it when the pieces have come to rest, 87EDB0 puts it back when the model loads again")]
    public nint SavedBrokenPose;

    /// <summary>Colour the debug menu lays over the model.</summary>
    [FieldOffset(0x260)]
    [Source("87C590 draws it with 866180 (CSObjModelColor)")]
    public ObjDebugColor DebugColor;

    /// <summary>The object is registered with places to grab, hang on or hug.</summary>
    [FieldOffset(0x2C0)]
    [Source("87B440 stores the result of registering the action edges of the model here, 87C500 clears it")]
    public bool HasActionEdges;

    [FieldOffset(0x2C8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>
    /// Bit 1: IsBoundingBoxDrawn. Debug menu switch: draws the bounding box (87BD90 prints it as IsDispAabb)<br/>
    /// Bit 2: IsPhysicsDrawn. Debug menu switch: draws the physics bodies (87BD90 prints it as IsDispRigid)<br/>
    /// </summary>
    [FieldOffset(0x2D8)]
    public byte Flags_2D8;
    public readonly bool IsBoundingBoxDrawn => (Flags_2D8 >> 1 & 1) != 0;
    public readonly bool IsPhysicsDrawn => (Flags_2D8 >> 2 & 1) != 0;

    /// <summary>Request to make the broken object whole again. Only the debug menus were found to ask for it.</summary>
    [FieldOffset(0x2D9)]
    [Source("87F0F0 tests and clears it and restores a broken object with 87EBE0; 8787C0 and 87B8E0 set it, both from debug menus (897CD0 for all objects)")]
    public bool IsRestoreRequested;

    /// <summary>Request to set the object on fire. Only the debug menu was found to ask for it; the other places that light an object do so without it.</summary>
    [FieldOffset(0x2DA)]
    [Source("87EEF0 tests and clears it and lights the object with 926DA0; the debug menu 87B8E0 sets it")]
    public bool IsBurnRequested;

    /// <summary>Request to end the fire at once.</summary>
    [FieldOffset(0x2DB)]
    [Source("87EEF0 tests and clears it and moves the fire to its end (926E70 with 1); 878780 sets it, called for every object by 897440 for EMEVD 2005[15] (90A090) and by a debug menu")]
    public bool IsBurnOutRequested;

    /// <summary>Request to put out the fire, so that the object can burn again. Only the debug menu was found to ask for it.</summary>
    [FieldOffset(0x2DC)]
    [Source("87EEF0 tests and clears it, takes the fire away with 926E20 and clears IsBurning and IsBurnt; the debug menu 87B8E0 sets it")]
    public bool IsBurnResetRequested;

    /// <summary>Debug switch meant to turn EffectiveMassScale on.</summary>
    [FieldOffset(0x2DD)]
    [Source("debug menu SoftContact, EffecttiveMassScaleEnable; no code was found that reads it")]
    public bool IsSoftContactMassScaled;

    /// <summary>Debug switch meant to turn PenetrationScale on.</summary>
    [FieldOffset(0x2DE)]
    [Source("debug menu SoftContact, PenetrationScaleEnable; no code was found that reads it")]
    public bool IsSoftContactDepthScaled;

    /// <summary>Meant as the mass factor of soft contacts, set in the debug menu.</summary>
    [FieldOffset(0x2E0)]
    [Source("debug menu SoftContact, EffecttiveMassScale; constructor 872B40 sets 0.2; no code was found that reads it")]
    public float EffectiveMassScale;

    /// <summary>Meant as the factor on the contact distance of soft contacts, set in the debug menu.</summary>
    [FieldOffset(0x2E4)]
    [Source("debug menu SoftContact, PenetrationScale; constructor 872B40 sets 0.025; no code was found that reads it")]
    public float PenetrationScale;

    /// <summary>Entry of the object in the memory statistics.</summary>
    [FieldOffset(0x2E8)]
    [Source("872B40 makes it and registers it with CsResMemStatisticsImpl (10D7E30)")]
    public nint MemoryStatistics;

    /// <summary>Is told when the object hits something and starts the sound and the SFX.</summary>
    [FieldOffset(0x2F0)]
    [Source("87D530 makes it for objects moved by physics that have a contact sound or landing SFX")]
    public ObjInsCollisionListner* CollisionListener;

    /// <summary>Lets the wind push the object; null for no wind effect.</summary>
    [FieldOffset(0x2F8)]
    [Source("87D530 makes it from ObjectParam.windEffectType and windEffectRate; debug menu Wind Effect Module")]
    public ObjWindEffect* WindEffect;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 882530; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x300)]
    public ulong Unk_300;

    /// <summary>Removes the object after a time; null for map objects.</summary>
    [FieldOffset(0x308)]
    [Source("87D530 makes it for objects the game made itself with a life time above 0; 882C30 fades and removes the object at the end")]
    public ObjLifeTimer* LifeTimer;

    /// <summary>Fades the broken pieces out; null when they stay.</summary>
    [FieldOffset(0x310)]
    [Source("87D530 makes it for broken states with ObjectParam.FragmentInvisibleTime above 0")]
    public ObjFragmentFade* FragmentFade;

    /// <summary>Changes material values of the model.</summary>
    [FieldOffset(0x318)]
    [Source("8774E0 returns it, 879A30 updates it")]
    public CSObjModelParamModifierModule* ModelParamModifier;

    /// <summary>State of the object's cloth.</summary>
    [FieldOffset(0x320)]
    [Source("constructor 872B40 builds it with 10484E0")]
    public SprjClothState ClothState;

    /// <summary>Seconds after the model was set up in which the physics does not stop.</summary>
    [FieldOffset(0x354)]
    [Source("87D530 sets it to 3, 87FB90 counts it down and lets the bodies fall asleep only after it")]
    public float PhysicsStartTimer;

    /// <summary>Seconds until the broken pieces are frozen.</summary>
    [FieldOffset(0x358)]
    [Source("87D530 copies ObjectParam.breakStopTime for broken states, 87FB90 counts it down and freezes the bodies at 0")]
    public float PhysicsStopTimer;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x360)]
    public ulong Unk_360;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x368)]
    public ulong Unk_368;

    /// <summary>Scale of the object along its own axes.</summary>
    [FieldOffset(0x380)]
    [Source("87BD90 prints it as the scale edited in the map; 870760 fills it from the map part")]
    public fixed float Scale[3];

    /// <summary>One bit for each of the object's first 16 action edges that was switched on or off by a script.</summary>
    [FieldOffset(0x38C)]
    [Source("8789B0 sets the bit of the action edge an event script switches; 87B440 repeats the switches after registering")]
    public ushort ActionEdgeOverrideMask;

    /// <summary>On or off for each bit of ActionEdgeOverrideMask.</summary>
    [FieldOffset(0x38E)]
    [Source("8789B0 sets or clears the bit with the given state")]
    public ushort ActionEdgeOverrideValues;

    /// <summary>Debug menu choice of how the object's place is written out.</summary>
    [FieldOffset(0x390)]
    [Source("87BD90 prints its name in the line Export MapStudio")]
    public byte DebugExportMode;
}
