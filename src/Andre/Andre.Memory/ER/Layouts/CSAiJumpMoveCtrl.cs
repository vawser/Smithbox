using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiJumpMoveCtrl</summary>
[GameClass("CS::CSAiJumpMoveCtrl", Vtable = 0x2A06540, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSAiJumpMoveCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x30)] public float Unk_30;
    [FieldOffset(0x34)] public float Unk_34;
    [FieldOffset(0x38)] public float Unk_38;
    [FieldOffset(0x3C)] public float Unk_3C;
    [FieldOffset(0x50)] public float Unk_50;
    [FieldOffset(0x54)] public float Unk_54;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x5C)] public float Unk_5C;
}
