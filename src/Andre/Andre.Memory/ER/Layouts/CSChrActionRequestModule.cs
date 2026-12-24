using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrActionRequestModule</summary>
[GameClass("CS::CSChrActionRequestModule", Vtable = 0x2A34790, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSChrActionRequestModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0xF0)] [Source("state machine 1111 移動リクエスト継続時間")] public float MoveRequestDuration;
    [FieldOffset(0xF4)] [Source("state machine 106 AI行動タイプを取得")] public uint AiActionType;
    [FieldOffset(0xF8)] [Source("state machine 1104 ジェスチャーIDを取得")] public uint GestureId;
}
