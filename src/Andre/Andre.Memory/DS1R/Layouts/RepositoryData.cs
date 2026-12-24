using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::RepositoryData</summary>
[GameClass("NS_FRPG::RepositoryData", Vtable = 0x13DEA80, Size = 0x10018)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10018)]
public unsafe struct RepositoryData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x1A)]
    public byte Unk_1A;

    [FieldOffset(0x10010)]
    public uint Unk_10010;
}
