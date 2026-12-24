using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldInfoOwner</summary>
[GameClass("NS_SPRJ::WorldInfoOwner", Vtable = 0x29DCFC8, Size = 0xBA80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBA80)]
public unsafe struct WorldInfoOwner
{
    [FieldOffset(0x0)]
    public WorldRes Base;

    [FieldOffset(0x1A90)]
    public uint Unk_1A90;

    [FieldOffset(0x1A98)]
    public ulong Unk_1A98;

    [FieldOffset(0x1AA8)]
    public int Unk_1AA8;

    [FieldOffset(0x1AB0)]
    public ulong Unk_1AB0;

    [FieldOffset(0x1AC4)]
    public uint Unk_1AC4;
}
