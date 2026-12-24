using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrHookshotModule</summary>
[GameClass("CS::CSChrHookshotModule", Vtable = 0x2C123E8, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct CSChrHookshotModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] [Source("state machine 413 フックショット攻撃者との距離を取得")] public float HookshotAttackerDistance;
    [FieldOffset(0xC9)] [Source("state machine 411 フックショット接近を中断するか")] public byte CancelHookshotApproach;
    [FieldOffset(0xCB)] [Source("state machine 412 フックショット攻撃のヒット対象を取得")] public byte HookshotHitTarget;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0x10E)] public byte Unk_10E;
}
