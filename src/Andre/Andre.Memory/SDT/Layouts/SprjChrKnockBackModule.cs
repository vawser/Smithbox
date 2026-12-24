using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrKnockBackModule</summary>
[GameClass("NS_SPRJ::SprjChrKnockBackModule", Vtable = 0x2A83F90, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SprjChrKnockBackModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("state machine 1121 ノックバック距離取得")]
    public float KnockBackDistance;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
