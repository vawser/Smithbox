using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorModule. Runs the character's Havok behaviour graph</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x2C0FEF0, Size = 0x19F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19F0)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Moves the character for the behaviour graph.</summary>
    [FieldOffset(0x18)]
    [Source("function 4009C0 creates it and gives it to the behaviour character")]
    public CSBehCharaProxyDriver* CharaProxyDriver;

    /// <summary>Ray casts the behaviour graph asks for.</summary>
    [FieldOffset(0x20)]
    [Source("function 4009C0 creates it and gives it to the behaviour character")]
    public CSBehRaycastInterface* RaycastInterface;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x15A0)]
    public uint Unk_15A0;

    [FieldOffset(0x15A8)]
    public ulong Unk_15A8;

    [FieldOffset(0x15B0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Speed of the animations in this frame; 1 is normal.</summary>
    [FieldOffset(0x15C0)]
    [Source("update 4051A0 multiplies the frame time by it")]
    public float AnimSpeed;

    /// <summary>Speed asked for the next frame.</summary>
    [FieldOffset(0x15C4)]
    [Source("function 404F60 moves it to AnimSpeed and sets it back to 1")]
    public float NextAnimSpeed;

    [FieldOffset(0x16C8)]
    public ulong Unk_16C8;

    /// <summary>Furthest an ankle tilts forward or back to fit the ground, in radians.</summary>
    [FieldOffset(0x16D4)]
    [Source("NpcParam.maxAnklePitchAngle in radians")]
    public float MaxAnklePitchAngle;

    /// <summary>Furthest an ankle tilts sideways to fit the ground, in radians.</summary>
    [FieldOffset(0x16D8)]
    [Source("NpcParam.maxAnkleRollAngle in radians")]
    public float MaxAnkleRollAngle;

    [FieldOffset(0x17A8)]
    public ulong Unk_17A8;

    /// <summary>Time in seconds the graph moved on in this frame.</summary>
    [FieldOffset(0x17B0)]
    [Source("update 4051A0 stores the frame time after AnimSpeed")]
    public float DeltaTime;

    /// <summary>AnimSpeed of the last update.</summary>
    [FieldOffset(0x17B4)]
    [Source("update 4051A0 copies AnimSpeed into it")]
    public float LastAnimSpeed;

    [FieldOffset(0x17BC)]
    public byte Unk_17BC;

    [FieldOffset(0x17BD)]
    public byte Unk_17BD;

    [FieldOffset(0x17BE)]
    public byte Unk_17BE;

    [FieldOffset(0x17BF)]
    public byte Unk_17BF;

    [FieldOffset(0x17C0)]
    public ushort Unk_17C0;

    [FieldOffset(0x17C8)]
    public ulong Unk_17C8;

    [FieldOffset(0x17D0)]
    public byte Unk_17D0;

    [FieldOffset(0x17D4)]
    public uint Unk_17D4;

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

    [FieldOffset(0x1956)]
    public byte Unk_1956;

    [FieldOffset(0x1958)]
    public byte Unk_1958;

    [FieldOffset(0x1960)]
    public ulong Unk_1960;

    [FieldOffset(0x1968)]
    public ulong Unk_1968;

    [FieldOffset(0x1970)]
    public ulong Unk_1970;

    [FieldOffset(0x1978)]
    public ulong Unk_1978;
}
