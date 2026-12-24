using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrCtrl", Vtable = 0x2A2E6B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B8)]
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
    [FieldOffset(0xD8)] public CSAiJumpMoveCtrl* AiJumpMoveCtrl;
    [FieldOffset(0xE0)] public CSChrModelPosEasing* ChrModelPosEasing;
    [FieldOffset(0xF0)] public uint Unk_F0;
    [FieldOffset(0x100)] public float Unk_100;
    [FieldOffset(0x104)] public float Unk_104;
    [FieldOffset(0x108)] public float Unk_108;
    [FieldOffset(0x10C)] public float Unk_10C;
    [FieldOffset(0x124)] public uint Unk_124;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x18C)] [Source("state machine 257 移動アニメパラメータID取得")] public int MoveAnimParamId;
    [FieldOffset(0x1E0)] public Vector4 Unk_1E0;
    [FieldOffset(0x230)] public Vector4 Unk_230;
    [FieldOffset(0x240)] public Vector4 Unk_240;
    [FieldOffset(0x250)] public Vector4 Unk_250;
    [FieldOffset(0x260)] public Vector4 Unk_260;
    [FieldOffset(0x2C0)] public Vector4 Unk_2C0;
    [FieldOffset(0x2D0)] public float Unk_2D0;
    [FieldOffset(0x2D4)] public float Unk_2D4;
    [FieldOffset(0x2D8)] public float Unk_2D8;
    [FieldOffset(0x2DC)] public float Unk_2DC;
    [FieldOffset(0x2F8)] public CSFD4LocationMtx44ChrEntity* CSFD4LocationMtx44ChrEntity;
    [FieldOffset(0x33C)] [Source("state machine 544 斜度取得")] public float SlopeAngle;
    [FieldOffset(0x3B0)] public ulong Unk_3B0;
}
