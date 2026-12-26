using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrCtrl</summary>
[GameClass("NS_SPRJ::ChrCtrl", Vtable = 0x29D2210, Size = 0x380)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x380)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character this controls.</summary>
    [FieldOffset(0x10)]
    [Source("7DEFA0, 7DF900 and most others read ChrIns modules at +1FF8 through it")]
    public ChrIns* Owner;

    /// <summary>Plays the character's animations.</summary>
    [FieldOffset(0x18)]
    [Source("7DDCF0 makes it with 985F20 and passes it the animation files")]
    public nint Animation;

    /// <summary>Not named yet. Seen: set to the result of 989040; points to an object: reads its +1310 (UInt64); passed as rcx to 989580.</summary>
    [FieldOffset(0x20)]
    public ChrCtrl_20* Unk_20;

    [FieldOffset(0x28)]
    [Source("7E1030 stores the result of 954250, which creates it (952060)")]
    public FrpgRagdollIns* Ragdoll;

    /// <summary>
    /// Is told what the ragdoll touches.<br/>
    /// Points to a NS_SPRJ::CSChrCollisionListner<br/>
    /// </summary>
    [FieldOffset(0x30)]
    [Source("7E1030 creates it (BCFDB0) and gives it to the ragdoll (9534C0)")]
    public nint RagdollCollisionListener;

    /// <summary>
    /// Is told about the breakable joints of the ragdoll.<br/>
    /// Points to a NS_SPRJ::FrpgCollisionListner<br/>
    /// </summary>
    [FieldOffset(0x38)]
    [Source("7E1030 creates it with the table of FrpgCollisionListner_BreakableConstraint and gives it to the ragdoll (9535D0)")]
    public nint RagdollBreakListener;

    /// <summary>Connects the bones of the ragdoll to those of the character.</summary>
    [FieldOffset(0x40)]
    [Source("7E1030 takes it from the model files (A0D320), keeps it only when its bone count matches the ragdoll and hands it to the ragdoll (9573B0)")]
    public nint RagdollMapper;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (UInt64); set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Collects the actions and flags that animations ask for.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 7DBAB0 creates it (7D6A90)")]
    public ActionCtrl* ActionCtrl;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Moves the character to a given place over a short time.</summary>
    [FieldOffset(0x90)]
    [Source("constructor 7DBAB0 builds it in place (BE6560)")]
    public CSChrHoverWarpCtrl HoverWarp;

    /// <summary>What controls the character: pad, AI or network.</summary>
    [FieldOffset(0x120)]
    [Source("7DD4C0 and 7DE3D0 set it and tell it the owner")]
    public ChrManipulator* Manipulator;

    /// <summary>Not named yet. Seen: passed as r8 to 985F20; set to 1.</summary>
    [FieldOffset(0x128)]
    public uint Unk_128;

    /// <summary>Not named yet. Seen: passed as r9 to 985F20; set to 1.</summary>
    [FieldOffset(0x12C)]
    public uint Unk_12C;

    /// <summary>Position and rotation of the model, in rows of four with the position in the fourth column.</summary>
    [FieldOffset(0x130)]
    [Source("7DDEF0 stores the result of 7DF230 here; A2C2B0 and A14210 copy it to the model")]
    public fixed float ModelMatrix[12];

    /// <summary>Inverse of ModelMatrix.</summary>
    [FieldOffset(0x160)]
    [Source("inferred: 7DDEF0 works it out from ModelMatrix with 7DD540 right after")]
    public fixed float InverseModelMatrix[12];

    /// <summary>
    /// Bit 0: IsControlAllowed. The character acts on its pad or its AI. Clear once an event script has stopped it; characters controlled over the network or by a replay still move then (constructor 7DBAB0 sets it; Lua StopPlayer (67CE60), 89CE10 and the event call 74FA20 store it through 9EDE00; 7DED90 and 7E2400 test it; with the bit clear 7DED90 goes on only when virtual F0 of the manipulator returns 1 (7EC1D0, 7F47A0))<br/>
    /// Bit 1: IsControlAllowedByStep. Like IsControlAllowed, but set by the game step: clear for the player during cutscenes and shortly after. Both must be set (constructor 7DBAB0 sets it; A75180 stores the value of A6D490 here for the player, which is off during a cutscene or an event state and for a few updates after; A73430 and 810180 clear it; 7DED90 and 7E2400 test it together with IsControlAllowed)<br/>
    /// </summary>
    [FieldOffset(0x190)]
    public byte Flags_190;
    public readonly bool IsControlAllowed => (Flags_190 >> 0 & 1) != 0;
    public readonly bool IsControlAllowedByStep => (Flags_190 >> 1 & 1) != 0;

    /// <summary>An event script has turned off moving.</summary>
    [FieldOffset(0x191)]
    [Source("Lua DisableMove (6895B0) and the event turn control 6DFED0")]
    public bool IsMoveDisabled;

    /// <summary>The character doesn't move at all, not even by animations.</summary>
    [FieldOffset(0x192)]
    [Source("Lua SetCompletelyNoMove (68D6D0); debug menu 7DD2D0, item for not moving at all; 7E1E20 then skips the movement")]
    public bool IsCompletelyNoMove;

    /// <summary>
    /// Bit 0: IsCollisionDisabled. Collision is off (7DE240 clears it with a true argument; the fall respawn 11D70E0 and event code 67C5F0 use it; 7DC270 then takes the collision filter without any hits)<br/>
    /// Bit 1: IsEventCollisionDisabled. An event script has turned off the collision (Lua SetColiEnable (68D6C0) through 9F5480 clears or sets it)<br/>
    /// Bit 6: IsChrDisabled. Collision is off because the character is disabled (9F5380 sets it when the character is disabled and clears it when it is enabled)<br/>
    /// </summary>
    [FieldOffset(0x194)]
    public byte Flags_194;
    public readonly bool IsCollisionDisabled => (Flags_194 >> 0 & 1) != 0;
    public readonly bool IsEventCollisionDisabled => (Flags_194 >> 1 & 1) != 0;
    public readonly bool IsChrDisabled => (Flags_194 >> 6 & 1) != 0;

    /// <summary>Collision flags in effect now.</summary>
    [FieldOffset(0x198)]
    [Source("7DF900 compares it with the flags at 194 before it changes the collision")]
    public uint AppliedCollisionFlags;

    /// <summary>The character is to be put to WarpPosition.</summary>
    [FieldOffset(0x19C)]
    [Source("virtual 70 (7DF1F0) sets it with the position and rotation below")]
    public bool IsWarpRequested;

    /// <summary>Position to put the character to.</summary>
    [FieldOffset(0x1A0)]
    [Source("virtual 70 (7DF1F0) stores its first argument")]
    public Vector4 WarpPosition;

    /// <summary>Rotation to put the character to.</summary>
    [FieldOffset(0x1B0)]
    [Source("virtual 70 (7DF1F0) stores its second argument")]
    public Vector4 WarpRotation;

    /// <summary>Collision filter of the ragdoll.</summary>
    [FieldOffset(0x1C4)]
    [Source("7E1030 gives it to the ragdoll (957150); 7DC270 builds the ragdoll's filter from it")]
    public uint RagdollFilterInfo;

    /// <summary>Movement of the animation in this frame (metres).</summary>
    [FieldOffset(0x1E0)]
    [Source("7E1820 takes it from the behaviour (B41C80); 7E1E20 scales it with BlockedMoveFactor and moves the character")]
    public Vector4 RootMotionMove;

    /// <summary>Not named yet. Seen: set to NS_SPRJ::ChrCtrl+1F0.</summary>
    [FieldOffset(0x1F0)]
    public Vector4 Unk_1F0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subps a calculation with NS_SPRJ::ChrCtrl+240 RootMotionCorrectFrames); used in mulps with NS_SPRJ::ChrCtrl+210; used in mulps with a calculation with NS_SPRJ::ChrCtrl+240 RootMotionCorrectFrames.</summary>
    [FieldOffset(0x210)]
    public Vector4 Unk_210;

    /// <summary>Frames left over which a movement difference is still paid out; -1 none.</summary>
    [FieldOffset(0x240)]
    [Source("7E1820 counts it down and moves the difference at 210 into RootMotionMove while it is above 0")]
    public int RootMotionCorrectFrames;

    /// <summary>Not named yet. Seen: asked for through 7DD290 by B32410; set to the result of virtual 80 of NS_SPRJ::ChrCtrl; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Turns the character.</summary>
    [FieldOffset(0x250)]
    [Source("7E8480, 7F3A00 and 7F3C90 create it (7D97E0) and turn with it")]
    public ChrTurnCtrl* TurnCtrl;

    /// <summary>The character may turn.</summary>
    [FieldOffset(0x259)]
    [Source("debug menu 7E0700 prints that it can or can't turn; 7E1E20")]
    public bool CanTurn;

    /// <summary>Height added to the model (metres), before HeightOffsetState and HeightOffsetCurve are applied.</summary>
    [FieldOffset(0x260)]
    [Source("debug menu 7DD2D0 (BF4810), base height offset; 7DEA00 adds up hitYOffset of NpcParam and the height from the foot IK each frame")]
    public float HeightOffset;

    /// <summary>How much of HeightOffset is used: 0 as HeightOffsetCurve says, 1 all of it, 2 none.</summary>
    [FieldOffset(0x264)]
    [Source("7F2B40 copies it from the player's own state; BF4760")]
    public int HeightOffsetState;

    /// <summary>How HeightOffset runs over HeightOffsetAnimId: 0 all of it, 1 comes in during the second half, 2 fades out quickly, 3 none.</summary>
    [FieldOffset(0x268)]
    [Source("event code 67C960 through 7DE2A0; BF4760")]
    public int HeightOffsetCurve;

    /// <summary>Slows the player's movement down while something blocks the way.</summary>
    [FieldOffset(0x26C)]
    [Source("7DE780 multiplies it by 0.8 down to 0.5 while the player hardly moves in spite of RootMotionSpeed, else by 1.2 up to 1; 7E1E20 scales the movement with it")]
    public float BlockedMoveFactor;

    /// <summary>Speed the animation asks for (metres per second).</summary>
    [FieldOffset(0x270)]
    [Source("7E1E20 divides the length of the movement by the frame time; 7DE780 compares it with 5")]
    public float RootMotionSpeed;

    /// <summary>Movement parameter sets to choose from.</summary>
    [FieldOffset(0x274)]
    [Source("7DCD50 returns the entry of CurrentMoveParamIndex; 7F2810 fills them for the player")]
    public fixed int MoveParamIds[20];

    /// <summary>Entry of MoveParamIds in use; -1 none.</summary>
    [FieldOffset(0x2C4)]
    [Source("debug menu 7DC890 CurrentMoveParamIdx; 7DCD50")]
    public int CurrentMoveParamIndex;

    /// <summary>Speed of a turn added from outside (radians per second).</summary>
    [FieldOffset(0x2C8)]
    [Source("7F3940 turns the player by it times the frame time while ExtraTurnTime runs")]
    public float ExtraTurnSpeed;

    /// <summary>Seconds the added turn goes on.</summary>
    [FieldOffset(0x2CC)]
    [Source("7F3940 counts it down")]
    public float ExtraTurnTime;

    /// <summary>Drops the added turn. On from the start; the behaviour scripts change it.</summary>
    [FieldOffset(0x2D0)]
    [Source("constructor 7DBAB0 sets it; HKS act 129 DisallowAdditiveTurning (B32C89) stores its argument; 7F3940 then sets ExtraTurnTime to 0")]
    public bool IsExtraTurnCancelled;

    /// <summary>The character may turn where it likes. Clear while it has to face its lock-on target; the added turn isn't used then.</summary>
    [FieldOffset(0x2D1)]
    [Source("constructor 7DBAB0 sets it, 7DE3C0 stores it: 9F6130 passes \"not locked on, or IsLockOnAngleFree\"; 7DA6B0 hands it to TurnCtrl; 7F3940 adds no turn without it")]
    public bool IsTurnFree;

    /// <summary>Extra rotation of the model.</summary>
    [FieldOffset(0x2E0)]
    [Source("7DF230 turns the model by it")]
    public Quaternion ModelRotationOffset;

    /// <summary>Offset of the model (metres).</summary>
    [FieldOffset(0x2F0)]
    [Source("7DF230 puts it in the position column of a matrix that the model is multiplied with")]
    public Vector3 ModelPositionOffset;

    /// <summary>Animations of a special standby set by an event: IDs for standing, damage, cancel, death and return, then whether to change to them. Null when none was set.</summary>
    [FieldOffset(0x300)]
    [Source("7F6190 names the entries; 7F5F10 fills it for an event (750780)")]
    public nint SpecialStandby;

    /// <summary>Animation whose progress drives HeightOffset; -1 none.</summary>
    [FieldOffset(0x308)]
    [Source("7DE2A0 sets it with HeightOffsetCurve; 7DCD90 takes the progress of that animation")]
    public int HeightOffsetAnimId;

    /// <summary>Height the foot IK moves the model by (metres).</summary>
    [FieldOffset(0x30C)]
    [Source("debug menu 7E0700, IK error height; 7E1C20 eases it and returns it, 7DEA00 adds it to HeightOffset")]
    public float FootIkHeight;

    /// <summary>How FootIkHeight goes back to 0: while the foot IK is off or finds no ground, or on a water surface.</summary>
    [FieldOffset(0x310)]
    [Source("debug menu 7DC890, FootIK interpolation parameters, printed by 11A1500; 7DC180 and 7E1C20")]
    public fixed float FootIkBlendParams[6];

    /// <summary>Height the character should have on the water surface.</summary>
    [FieldOffset(0x328)]
    [Source("time act event B578F0 stores the height of the water at the character plus its own value through B5AA40 and BF5550, but at least the character's height; BF5560 lets WaterSurfaceHeight follow it")]
    public float WaterSurfaceTargetHeight;

    /// <summary>Height of the water surface the character walks on.</summary>
    [FieldOffset(0x32C)]
    [Source("debug menu 7DC890 (BF5700), height of the water surface hit; 7DF230 places the model at it while WaterSurfaceOffset is not 0")]
    public float WaterSurfaceHeight;

    /// <summary>How far WaterSurfaceTargetHeight is above the character.</summary>
    [FieldOffset(0x330)]
    [Source("BF5550 stores WaterSurfaceTargetHeight minus the character's height; BF5560 lets WaterSurfaceOffset follow it; 7DF060 clears it")]
    public float WaterSurfaceTargetOffset;

    /// <summary>Offset to the height of the water surface.</summary>
    [FieldOffset(0x334)]
    [Source("debug menu 7DC890 (BF5700), height offset of the water surface hit, whose state shows On when it is not 0")]
    public float WaterSurfaceOffset;

    /// <summary>An animation holds the character up at the water surface in this update.</summary>
    [FieldOffset(0x338)]
    [Source("time act event B578F0 sets it while the water height is above the character; 7DF060 clears it after use; BF5560 goes back to the character's height without it; 7E1C20 then takes the foot IK height back to 0")]
    public bool IsOnWaterSurface;

    /// <summary>How the character asks to move in the next update: 0 as the ground says, 1 through the air, 2 under water.</summary>
    [FieldOffset(0x350)]
    [Source("HKS act 3002 ExecAirControl stores 1 and act 3011 SetUnderwater 2; 7E3020 stores 1 for some warps; 7E1E20 turns it into the MovementMode of the physics module (BC2BD0) and sets it back to 0")]
    public byte RequestedMovementMode;

    /// <summary>Controls the character instead of Manipulator.</summary>
    [FieldOffset(0x358)]
    [Source("9F5370 sets it (7DC7B0); 7E1820 and 9EFEA0 take it before Manipulator")]
    public ChrManipulator* ManipulatorOverride;

    /// <summary>Debug: doesn't collide with the map.</summary>
    [FieldOffset(0x360)]
    [Source("debug menu 7DC890, item for no map hits")]
    public bool DebugIsMapHitDisabled;

    /// <summary>The character may move.</summary>
    [FieldOffset(0x362)]
    [Source("debug menu 7E0700 prints that it can or can't move")]
    public bool CanMove;

    /// <summary>Debug: animation that the menu plays; -1 at first.</summary>
    [FieldOffset(0x370)]
    [Source("debug menu 7E0700, item for an animation test with animId")]
    public int DebugTestAnimId;

    /// <summary>Bit 0: IsGravityDisabledByAnim. An animation event has turned off gravity (debug menu 7E0700, gravity flag of the animation events, On when set)</summary>
    [FieldOffset(0x374)]
    public byte Flags_374;
    public readonly bool IsGravityDisabledByAnim => (Flags_374 >> 0 & 1) != 0;
}
