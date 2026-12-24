using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrCtrl", Vtable = 0x2C09110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C8)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public nint Unk_20;
    [FieldOffset(0x28)] public CSRagdollIns* RagdollIns;

    /// <summary>Points to a CS::CSChrCollisionListner</summary>
    [FieldOffset(0x30)] public nint ChrCollisionListner;
    [FieldOffset(0xB8)] public uint Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ChrCtrl_C8* Unk_C8;
    [FieldOffset(0xD0)] public ChrCtrl_D0* Unk_D0;

    /// <summary>Points to a CS::CSAiJumpMoveCtrl</summary>
    [FieldOffset(0xD8)] public nint AiJumpMoveCtrl;
    [FieldOffset(0xE0)] public ChrCtrl_E0* Unk_E0;
    [FieldOffset(0xE8)] public CSChrModelPosEasingWallEdgeLanding* ChrModelPosEasingWallEdgeLanding;
    [FieldOffset(0xF8)] public uint Unk_F8;
    [FieldOffset(0x110)] public float Unk_110;
    [FieldOffset(0x114)] public float Unk_114;
    [FieldOffset(0x118)] public float Unk_118;
    [FieldOffset(0x11C)] public float Unk_11C;
    [FieldOffset(0x134)] public uint Unk_134;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x19C)] [Source("state machine 257 移動アニメパラメータID取得")] public int MoveAnimParamId;
    [FieldOffset(0x1C0)] public Vector4 Unk_1C0;
    [FieldOffset(0x1D0)] public Vector4 Unk_1D0;
    [FieldOffset(0x1E0)] public Vector4 Unk_1E0;
    [FieldOffset(0x1F0)] public Vector4 Unk_1F0;
    [FieldOffset(0x240)] public Vector4 Unk_240;
    [FieldOffset(0x250)] public Vector4 Unk_250;
    [FieldOffset(0x260)] public Vector4 Unk_260;
    [FieldOffset(0x270)] public Vector4 Unk_270;
    [FieldOffset(0x2D0)] public Vector4 Unk_2D0;
    [FieldOffset(0x2E0)] public float Unk_2E0;
    [FieldOffset(0x2E4)] public float Unk_2E4;
    [FieldOffset(0x2E8)] public float Unk_2E8;
    [FieldOffset(0x2EC)] public float Unk_2EC;
    [FieldOffset(0x308)] public ChrCtrl_308* Unk_308;
    [FieldOffset(0x34C)] [Source("state machine 544 斜度取得")] public float SlopeAngle;
    [FieldOffset(0x3C0)] public ulong Unk_3C0;
}
