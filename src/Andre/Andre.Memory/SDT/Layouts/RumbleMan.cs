using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::RumbleManImp</summary>
[GameClass("NS_SPRJ::RumbleManImp", Vtable = 0x2A01188, Size = 0x5240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5240)]
public unsafe struct RumbleMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x5010)]
    public uint Unk_5010;

    [FieldOffset(0x5014)]
    public ushort Unk_5014;

    [FieldOffset(0x5218)]
    public ulong Unk_5218;

    [FieldOffset(0x5220)]
    public byte Unk_5220;

    [FieldOffset(0x5221)]
    public byte Unk_5221;

    [FieldOffset(0x5228)]
    public ulong Unk_5228;
}
