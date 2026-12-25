using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorModule. Runs the character's Havok behaviour graph</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x2A37D58, Size = 0x19C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19C0)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character inside the Havok behaviour system, with its graph and variables.</summary>
    [FieldOffset(0x10)]
    [Source("function 4197B0 gets it from CSBehaviorImp for the character; nearly all others work on it")]
    public nint BehaviorCharacter;

    /// <summary>Moves the character for the behaviour graph.</summary>
    [FieldOffset(0x18)]
    [Source("constructor")]
    public CSBehCharaProxyDriver* CharaProxyDriver;

    /// <summary>Ray casts the behaviour graph asks for.</summary>
    [FieldOffset(0x20)]
    [Source("function 4197B0 creates it and gives it to the behaviour character through C0A4D0")]
    public CSBehRaycastInterface* RaycastInterface;

    /// <summary>Rules by which bones are moved after the animation.</summary>
    [FieldOffset(0x28)]
    [Source("function 4197B0 takes it from the character's resources; 41DA70 has it change the pose by RuntimeBoneControlParam")]
    public nint BoneControl;

    /// <summary>Movement of the root in the last behaviour update.</summary>
    [FieldOffset(0x30)]
    [Source("the proxy driver's C472B0 stores the motion the graph gives here through 41C3C0")]
    public Vector4 RootMotionTranslation;

    /// <summary>Rotation of the root in the last behaviour update.</summary>
    [FieldOffset(0x40)]
    [Source("the proxy driver's C472B0 stores the motion the graph gives here through 41C3C0")]
    public Quaternion RootMotionRotation;

    /// <summary>Scale of the root in the last behaviour update.</summary>
    [FieldOffset(0x50)]
    [Source("the proxy driver's C472B0 stores the motion the graph gives here through 41C3C0")]
    public Vector4 RootMotionScale;

    /// <summary>Not named yet. Seen: address passed as rdx to C46250; set to 0.</summary>
    [FieldOffset(0x15A0)]
    public uint Unk_15A0;

    /// <summary>Behaviour data loaded for the character.</summary>
    [FieldOffset(0x15A8)]
    [Source("function 4197B0 takes it from the character's resources (the block that also has BoneControl)")]
    public nint BehaviorResource;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x15B0)]
    public nint FD4TimeTemplate_float;

    /// <summary>Time of the frame in seconds before any animation speed.</summary>
    [FieldOffset(0x15B8)]
    [Source("function 41C520 stores the frame time here; update 41DD30 multiplies it with the speeds to get DeltaTime")]
    public float FrameTime;

    /// <summary>Speed of the animations in this frame; 1 is normal.</summary>
    [FieldOffset(0x15C0)]
    [Source("update 41DD30 multiplies the frame time by it")]
    public float AnimSpeed;

    /// <summary>Speed asked for the next frame.</summary>
    [FieldOffset(0x15C4)]
    [Source("function 41DAC0 moves it to AnimSpeed and sets it back to 1")]
    public float NextAnimSpeed;

    /// <summary>Counts the reports of the graph in this update, down from 1.</summary>
    [FieldOffset(0x15C8)]
    [Source("update 41DD30 sets it to 1 before it runs the graph; 41BDF0 lowers it each time the graph reports back and acts by it")]
    public int UpdatesLeft;

    /// <summary>Index in the behaviour graph of each variable the game sets, by the game's own number; -1 if the graph doesn't have it.</summary>
    [FieldOffset(0x15D0)]
    [Source("function 4197B0 looks up 41 variables by name; 41BA70 turns a fixed number into the variable")]
    public fixed int VariableIndices[41];

    /// <summary>Number of used VariableIndices.</summary>
    [FieldOffset(0x1678)]
    [Source("function 4197B0 raises it with each entry of VariableIndices")]
    public ulong VariableCount;

    /// <summary>Furthest an ankle tilts forward or back to fit the ground, in radians.</summary>
    [FieldOffset(0x1684)]
    [Source("NpcParam.maxAnklePitchAngle in radians")]
    public float MaxAnklePitchAngle;

    /// <summary>Furthest an ankle tilts sideways to fit the ground, in radians.</summary>
    [FieldOffset(0x1688)]
    [Source("NpcParam.maxAnkleRollAngle in radians")]
    public float MaxAnkleRollAngle;

    /// <summary>Number of behaviour variables the time act sets, 16 at most.</summary>
    [FieldOffset(0x1758)]
    [Source("function 41DEB0 adds an entry of 12 bytes to the list before it for a value of the time act; 41F7B0 goes through them")]
    public ulong SetVariableCount;

    /// <summary>Time in seconds the graph moved on in this frame.</summary>
    [FieldOffset(0x1760)]
    [Source("update 41DD30 stores the frame time after AnimSpeed")]
    public float DeltaTime;

    /// <summary>AnimSpeed of the last update.</summary>
    [FieldOffset(0x1764)]
    [Source("update 41DD30 copies AnimSpeed into it")]
    public float LastAnimSpeed;

    /// <summary>DebugAnimSpeed used in the last update.</summary>
    [FieldOffset(0x1768)]
    [Source("update 41DD30 stores DebugAnimSpeed of the behaviour data module here after running the graph")]
    public float LastDebugAnimSpeed;

    /// <summary>The behaviour is updated in full although the character updates rarely.</summary>
    [FieldOffset(0x176C)]
    [Source("function 3CC920 sets it through 41C3B0 for a character with its own animation blend; 420290 then does not ask for the cheaper update and clears it")]
    public bool IsFullUpdateForced;

    /// <summary>One of the states in the first state list is changing.</summary>
    [FieldOffset(0x176D)]
    [Source("function 41DCA0 sets it to the answer of the first state list; 41BAD0 gives it out to the AI")]
    public bool IsStateChanging;

    /// <summary>A state of the first state list changed in the last update.</summary>
    [FieldOffset(0x176E)]
    [Source("function 41DCA0 moves HasStateChange here; 41BAD0 gives it out to the AI")]
    public bool HadStateChange;

    /// <summary>A state change came in that the first state list follows.</summary>
    [FieldOffset(0x176F)]
    [Source("function 41F0B0 sets it when a changed state belongs to the first state list; 41DCA0 clears it")]
    public bool HasStateChange;

    /// <summary>One of the states in the second state list is changing.</summary>
    [FieldOffset(0x1770)]
    [Source("function 41BDF0 sets it to the answer of the second state list, which is sent to other players; 41BAF0 gives it out")]
    public bool IsSyncStateChanging;

    /// <summary>A state of the second state list changed in the last update.</summary>
    [FieldOffset(0x1771)]
    [Source("function 41BDF0 sets it from HasSyncStateChange; 41BAF0 gives it out")]
    public bool HadSyncStateChange;

    /// <summary>A state change came in that the second state list follows.</summary>
    [FieldOffset(0x1772)]
    [Source("function 41F0B0 sets it when a changed state belongs to the second state list; 41BDF0 moves it to the flag before it")]
    public bool HasSyncStateChange;

    /// <summary>Not named yet. Seen: passed as rdx to C16760; set to 0.</summary>
    [FieldOffset(0x1778)]
    public ulong Unk_1778;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 435890; set to 0.</summary>
    [FieldOffset(0x1780)]
    public byte Unk_1780;

    /// <summary>Which talk target the twists aimed at in this update; 0 if none.</summary>
    [FieldOffset(0x1784)]
    [Source("function 41C5E0 sets it to 1 or 2 by which target of the talk module a twist used; 41DCA0 clears it")]
    public int TwistTargetKind;

    /// <summary>TwistTargetKind of the last update.</summary>
    [FieldOffset(0x1788)]
    [Source("function 41DCA0 copies TwistTargetKind here; 41C5E0 compares it to keep aiming at the old place")]
    public int LastTwistTargetKind;

    /// <summary>Last position of the talk target the twists aimed at.</summary>
    [FieldOffset(0x1790)]
    [Source("function 41C5E0 stores the position of the talk target here and uses it when the target is gone")]
    public Vector4 TwistTargetPosition;

    /// <summary>Bone index of RootPos.</summary>
    [FieldOffset(0x17A0)]
    [Source("function 4197B0 looks \"RootPos\" up")]
    public int RootPosBoneIndex;

    /// <summary>Bone index of L_Foot_Target.</summary>
    [FieldOffset(0x17A4)]
    [Source("function 4197B0 looks \"L_Foot_Target\" up")]
    public int LeftFootTargetBoneIndex;

    /// <summary>Bone index of R_Foot_Target.</summary>
    [FieldOffset(0x17A8)]
    [Source("function 4197B0 looks \"R_Foot_Target\" up")]
    public int RightFootTargetBoneIndex;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x17B0)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1926)]
    public byte Unk_1926;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1928)]
    public ushort Unk_1928;

    /// <summary>Allocator of the FixedBones list.</summary>
    [FieldOffset(0x1930)]
    [Source("DLVector: allocator at the start")]
    public nint FixedBonesAllocator;

    /// <summary>First of the bone positions held for bones that the animation fixes in place.</summary>
    [FieldOffset(0x1938)]
    [Source("DLVector of 64-byte entries: 41F9F0 looks for the number of a \"BoneFixPos\" variable in it")]
    public nint FixedBonesBegin;

    /// <summary>Address after the last FixedBones entry.</summary>
    [FieldOffset(0x1940)]
    [Source("DLVector: end of the used entries")]
    public nint FixedBonesEnd;

    /// <summary>Address after the last FixedBones entry there is room for.</summary>
    [FieldOffset(0x1948)]
    [Source("DLVector: end of the buffer")]
    public nint FixedBonesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4DB7C12.</summary>
    [FieldOffset(0x1958)]
    public ulong Unk_1958;

    /// <summary>Not named yet. Seen: set to the result of 5BCFBFF; set to 0.</summary>
    [FieldOffset(0x1960)]
    public ulong Unk_1960;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4DB7C12.</summary>
    [FieldOffset(0x1988)]
    public ulong Unk_1988;

    /// <summary>Not named yet. Seen: set to the result of 5BCFBFF; set to 0.</summary>
    [FieldOffset(0x1990)]
    public ulong Unk_1990;
}
