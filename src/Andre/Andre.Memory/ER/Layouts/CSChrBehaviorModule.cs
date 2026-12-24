using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorModule. Runs the character's Havok behaviour graph</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x2A37D58, Size = 0x19C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19C0)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Moves the character for the behaviour graph.</summary>
    [FieldOffset(0x18)]
    [Source("constructor")]
    public CSBehCharaProxyDriver* CharaProxyDriver;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x15B0)]
    public nint FD4TimeTemplate_float;

    /// <summary>Speed of the animations in this frame; 1 is normal.</summary>
    [FieldOffset(0x15C0)]
    [Source("update 41DD30 multiplies the frame time by it")]
    public float AnimSpeed;

    /// <summary>Speed asked for the next frame.</summary>
    [FieldOffset(0x15C4)]
    [Source("function 41DAC0 moves it to AnimSpeed and sets it back to 1")]
    public float NextAnimSpeed;

    /// <summary>Furthest an ankle tilts forward or back to fit the ground, in radians.</summary>
    [FieldOffset(0x1684)]
    [Source("NpcParam.maxAnklePitchAngle in radians")]
    public float MaxAnklePitchAngle;

    /// <summary>Furthest an ankle tilts sideways to fit the ground, in radians.</summary>
    [FieldOffset(0x1688)]
    [Source("NpcParam.maxAnkleRollAngle in radians")]
    public float MaxAnkleRollAngle;

    /// <summary>Time in seconds the graph moved on in this frame.</summary>
    [FieldOffset(0x1760)]
    [Source("update 41DD30 stores the frame time after AnimSpeed")]
    public float DeltaTime;

    /// <summary>AnimSpeed of the last update.</summary>
    [FieldOffset(0x1764)]
    [Source("update 41DD30 copies AnimSpeed into it")]
    public float LastAnimSpeed;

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

    [FieldOffset(0x1930)]
    public ulong Unk_1930;

    [FieldOffset(0x1938)]
    public ulong Unk_1938;

    [FieldOffset(0x1958)]
    public ulong Unk_1958;

    [FieldOffset(0x1960)]
    public ulong Unk_1960;

    [FieldOffset(0x1988)]
    public ulong Unk_1988;

    [FieldOffset(0x1990)]
    public ulong Unk_1990;
}
