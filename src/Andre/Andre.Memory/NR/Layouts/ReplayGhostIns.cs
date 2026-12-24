using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ReplayGhostIns</summary>
[GameClass("CS::ReplayGhostIns", Vtable = 0x2C1A450, Size = 0x7C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C0)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)]
    public PlayerIns Base;

    [FieldOffset(0x7A0)]
    public ulong Unk_7A0;

    [FieldOffset(0x7AC)]
    public uint Unk_7AC;

    /// <summary>Opacity of the ghost; 0 or less is invisible.</summary>
    [FieldOffset(0x7B0)]
    [Source("same use as in ER, function 4FD7B0")]
    public float Opacity;

    /// <summary>A ghost at a Site of Grace.</summary>
    [FieldOffset(0x7B4)]
    [Source("same use as in ER, function 4FD7B0")]
    public bool IsBonfireGhost;

    [FieldOffset(0x7B5)]
    public ushort Unk_7B5;

    [FieldOffset(0x7B7)]
    public byte Unk_7B7;
}
