using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlacementDebugManagerImpl</summary>
[GameClass("NS_SPRJ::CSPlacementDebugManagerImpl", Vtable = 0x2A9C9A0, Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct CSPlacementDebugManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public byte Unk_C;

    [FieldOffset(0xD)]
    public byte Unk_D;

    [FieldOffset(0x248)]
    public long Unk_248;
}
