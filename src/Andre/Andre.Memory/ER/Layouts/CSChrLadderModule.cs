using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrLadderModule</summary>
[GameClass("CS::CSChrLadderModule", Vtable = 0x2A3D2B0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrLadderModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] [Source("state machine 267 はしごアクション状態取得")] public sbyte LadderState;
}
