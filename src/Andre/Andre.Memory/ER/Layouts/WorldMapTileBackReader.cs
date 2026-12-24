using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapTileBackReader</summary>
[GameClass("CS::WorldMapTileBackReader", Vtable = 0x2ADCC80, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct WorldMapTileBackReader
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;
}
