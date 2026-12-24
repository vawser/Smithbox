using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrEventModule</summary>
[GameClass("CS::CSChrEventModule", Vtable = 0x2A3A378, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSChrEventModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] [Source("state machine 251 特殊待機アニメID取得")] public uint SpecialIdleAnimId;
}
