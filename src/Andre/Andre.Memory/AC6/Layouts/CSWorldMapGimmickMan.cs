using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldMapGimmickMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldMapGimmickMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5248)]
public unsafe struct CSWorldMapGimmickMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x5200)]
    public ulong Unk_5200;

    [FieldOffset(0x5238)]
    public uint Unk_5238;

    [FieldOffset(0x5240)]
    public ulong Unk_5240;
}
