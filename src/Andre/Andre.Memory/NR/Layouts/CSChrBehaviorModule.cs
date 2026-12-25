using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorModule. Runs the character's Havok behaviour graph</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x2C0FEF0, Size = 0x19F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19F0)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character inside the Havok behaviour system, with its graph and variables.</summary>
    [FieldOffset(0x10)]
    [Source("function 4009C0 gets it from CSBehaviorImp for the character; nearly all others work on it")]
    public nint BehaviorCharacter;

    /// <summary>Moves the character for the behaviour graph.</summary>
    [FieldOffset(0x18)]
    [Source("function 4009C0 creates it and gives it to the behaviour character")]
    public CSBehCharaProxyDriver* CharaProxyDriver;

    /// <summary>Ray casts the behaviour graph asks for.</summary>
    [FieldOffset(0x20)]
    [Source("function 4009C0 creates it and gives it to the behaviour character")]
    public CSBehRaycastInterface* RaycastInterface;

    /// <summary>Rules by which bones are moved after the animation.</summary>
    [FieldOffset(0x28)]
    [Source("function 4009C0 takes it from the character's resources; 404F10 has it change the pose by RuntimeBoneControlParam")]
    public nint BoneControl;

    /// <summary>Movement of the root in the last behaviour update.</summary>
    [FieldOffset(0x30)]
    [Source("the proxy driver's D7F950 stores the motion the graph gives here through 403800")]
    public Vector4 RootMotionTranslation;

    /// <summary>Rotation of the root in the last behaviour update.</summary>
    [FieldOffset(0x40)]
    [Source("the proxy driver's D7F950 stores the motion the graph gives here through 403800")]
    public Quaternion RootMotionRotation;

    /// <summary>Scale of the root in the last behaviour update.</summary>
    [FieldOffset(0x50)]
    [Source("the proxy driver's D7F950 stores the motion the graph gives here through 403800")]
    public Vector4 RootMotionScale;

    /// <summary>Not named yet. Seen: address passed as rdx to C9EAE9; set to 0.</summary>
    [FieldOffset(0x15A0)]
    public uint Unk_15A0;

    /// <summary>Behaviour data loaded for the character.</summary>
    [FieldOffset(0x15A8)]
    [Source("function 4009C0 takes it from the character's resources (the block that also has BoneControl)")]
    public nint BehaviorResource;

    /// <summary>Time of the frame in seconds before any animation speed.</summary>
    [FieldOffset(0x15B8)]
    [Source("function 403950 stores the frame time here; update 4051A0 multiplies it with the speeds to get DeltaTime")]
    public float FrameTime;

    /// <summary>Speed of the animations in this frame; 1 is normal.</summary>
    [FieldOffset(0x15C0)]
    [Source("update 4051A0 multiplies the frame time by it")]
    public float AnimSpeed;

    /// <summary>Speed asked for the next frame.</summary>
    [FieldOffset(0x15C4)]
    [Source("function 404F60 moves it to AnimSpeed and sets it back to 1")]
    public float NextAnimSpeed;

    /// <summary>Counts the reports of the graph in this update, down from 1.</summary>
    [FieldOffset(0x15C8)]
    [Source("update 4051A0 sets it to 1 before it runs the graph; 403100 lowers it each time the graph reports back and acts by it")]
    public int UpdatesLeft;

    /// <summary>Index in the behaviour graph of each variable the game sets, by the game's own number; -1 if the graph doesn't have it.</summary>
    [FieldOffset(0x15D0)]
    [Source("function 4009C0 looks up 61 variables by name; 402ED0 turns a fixed number into the variable")]
    public fixed int VariableIndices[61];

    /// <summary>Number of used VariableIndices.</summary>
    [FieldOffset(0x16C8)]
    [Source("function 4009C0 raises it with each entry of VariableIndices")]
    public ulong VariableCount;

    /// <summary>Furthest an ankle tilts forward or back to fit the ground, in radians.</summary>
    [FieldOffset(0x16D4)]
    [Source("NpcParam.maxAnklePitchAngle in radians")]
    public float MaxAnklePitchAngle;

    /// <summary>Furthest an ankle tilts sideways to fit the ground, in radians.</summary>
    [FieldOffset(0x16D8)]
    [Source("NpcParam.maxAnkleRollAngle in radians")]
    public float MaxAnkleRollAngle;

    /// <summary>Number of behaviour variables the time act sets, 16 at most.</summary>
    [FieldOffset(0x17A8)]
    [Source("403930, which time act code 410CA0 calls, puts a variable and its value in the list of 12-byte entries before it; 406BE0 goes through them")]
    public ulong SetVariableCount;

    /// <summary>Time in seconds the graph moved on in this frame.</summary>
    [FieldOffset(0x17B0)]
    [Source("update 4051A0 stores the frame time after AnimSpeed")]
    public float DeltaTime;

    /// <summary>AnimSpeed of the last update.</summary>
    [FieldOffset(0x17B4)]
    [Source("update 4051A0 copies AnimSpeed into it")]
    public float LastAnimSpeed;

    /// <summary>DebugAnimSpeed used in the last update.</summary>
    [FieldOffset(0x17B8)]
    [Source("update 4051A0 stores DebugAnimSpeed of the behaviour data module here after running the graph")]
    public float LastDebugAnimSpeed;

    /// <summary>The behaviour is updated in full although the character updates rarely.</summary>
    [FieldOffset(0x17BC)]
    [Source("function 3A2340 sets it through 4037F0; the update then does not ask for the cheaper update and clears it")]
    public bool IsFullUpdateForced;

    /// <summary>One of the states in the first state list is changing.</summary>
    [FieldOffset(0x17BD)]
    [Source("function 405110 sets it to the answer of the first state list; 402F30 gives it out to the AI")]
    public bool IsStateChanging;

    /// <summary>A state of the first state list changed in the last update.</summary>
    [FieldOffset(0x17BE)]
    [Source("function 405110 moves HasStateChange here; 402F30 gives it out to the AI")]
    public bool HadStateChange;

    /// <summary>A state change came in that the first state list follows.</summary>
    [FieldOffset(0x17BF)]
    [Source("function 403100 sets it when a changed state belongs to the first state list; 405110 clears it")]
    public bool HasStateChange;

    /// <summary>One of the states in the second state list is changing.</summary>
    [FieldOffset(0x17C0)]
    [Source("function 403100 sets it to the answer of the second state list, which is sent to other players; 402F50 gives it out")]
    public bool IsSyncStateChanging;

    /// <summary>A state of the second state list changed in the last update.</summary>
    [FieldOffset(0x17C1)]
    [Source("function 403100 sets it from HasSyncStateChange; 402F50 gives it out")]
    public bool HadSyncStateChange;

    /// <summary>A state change came in that the second state list follows.</summary>
    [FieldOffset(0x17C2)]
    [Source("function 403100 sets it when a changed state belongs to the second state list; 403100 moves it to the flag before it")]
    public bool HasSyncStateChange;

    /// <summary>Not named yet. Seen: passed as rdx to D50C80; set to 0.</summary>
    [FieldOffset(0x17C8)]
    public ulong Unk_17C8;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 424DC0; set to 0.</summary>
    [FieldOffset(0x17D0)]
    public byte Unk_17D0;

    /// <summary>Which talk target the twists aimed at in this update; 0 if none.</summary>
    [FieldOffset(0x17D4)]
    [Source("function 403A10 sets it to 1 or 2 by which target of the talk module a twist used; 405110 clears it")]
    public int TwistTargetKind;

    /// <summary>TwistTargetKind of the last update.</summary>
    [FieldOffset(0x17D8)]
    [Source("function 405110 copies TwistTargetKind here; 403A10 compares it to keep aiming at the old place")]
    public int LastTwistTargetKind;

    /// <summary>Last position of the talk target the twists aimed at.</summary>
    [FieldOffset(0x17E0)]
    [Source("function 403A10 stores the position of the talk target here and uses it when the target is gone")]
    public Vector4 TwistTargetPosition;

    /// <summary>Bone index of RootPos.</summary>
    [FieldOffset(0x17F0)]
    [Source("function 4009C0 looks \"RootPos\" up")]
    public int RootPosBoneIndex;

    /// <summary>Bone index of L_Foot_Target.</summary>
    [FieldOffset(0x17F4)]
    [Source("function 4009C0 looks \"L_Foot_Target\" up")]
    public int LeftFootTargetBoneIndex;

    /// <summary>Bone index of R_Foot_Target.</summary>
    [FieldOffset(0x17F8)]
    [Source("function 4009C0 looks \"R_Foot_Target\" up")]
    public int RightFootTargetBoneIndex;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1800)]
    public nint DLNonCopyable;

    /// <summary>Debug display: index of the one bone to label; -1 is all.</summary>
    [FieldOffset(0x1950)]
    [Source("function 401630 (draws the skeleton with the text \"[ID:%d]\") shows only this bone unless it is -1")]
    public int DebugBoneIndex;

    /// <summary>Debug display: draws the skeleton.</summary>
    [FieldOffset(0x1954)]
    [Source("function 401630 draws lines from each bone to its parent while it is set")]
    public bool ShowSkeleton;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1956)]
    public byte Unk_1956;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x1958)]
    public byte Unk_1958;

    /// <summary>Allocator of the FixedBones list.</summary>
    [FieldOffset(0x1960)]
    [Source("DLVector: allocator at the start")]
    public nint FixedBonesAllocator;

    /// <summary>First of the bone positions held for bones that the animation fixes in place.</summary>
    [FieldOffset(0x1968)]
    [Source("DLVector of 64-byte entries: 406E00 looks for the number of a \"BoneFixPos\" variable in it")]
    public nint FixedBonesBegin;

    /// <summary>Address after the last FixedBones entry.</summary>
    [FieldOffset(0x1970)]
    [Source("DLVector: end of the used entries")]
    public nint FixedBonesEnd;

    /// <summary>Address after the last FixedBones entry there is room for.</summary>
    [FieldOffset(0x1978)]
    [Source("DLVector: end of the buffer")]
    public nint FixedBonesCapacityEnd;
}
