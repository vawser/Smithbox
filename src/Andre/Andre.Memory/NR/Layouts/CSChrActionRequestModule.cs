using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrActionRequestModule</summary>
[GameClass("CS::CSChrActionRequestModule", Vtable = 0x2C0C808, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSChrActionRequestModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x50)] public CSChrActionRequestModule* Unk_50;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x110)] [Source("state machine 1111 移動リクエスト継続時間")] public float MoveRequestDuration;
    [FieldOffset(0x114)] [Source("state machine 106 AI行動タイプを取得")] public uint AiActionType;
    [FieldOffset(0x118)] [Source("state machine 1104 ジェスチャーIDを取得")] public uint GestureId;
}
