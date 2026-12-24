using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSBloodMessageGhostWatcherImp</summary>
[GameClass("NS_SPRJ::CSBloodMessageGhostWatcherImp", Vtable = 0x2B32578, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSBloodMessageGhostWatcherImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x50)]
    public CSBloodMessageGhostWatcherImp* Unk_50;
}
