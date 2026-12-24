using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrActionRequestModule</summary>
[GameClass("NS_SPRJ::SprjChrActionRequestModule", Vtable = 0x288E8C0, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct SprjChrActionRequestModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x110)]
    [Source("state machine 1111 移動リクエスト継続時間")]
    public float MoveRequestDuration;

    [FieldOffset(0x118)]
    [Source("state machine 1104 ジェスチャーリクエスト番号を取得")]
    public uint GestureId;
}
