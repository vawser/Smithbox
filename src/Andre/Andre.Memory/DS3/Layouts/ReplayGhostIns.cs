using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ReplayGhostIns</summary>
[GameClass("NS_SPRJ::ReplayGhostIns", Vtable = 0x2858AA8, Size = 0x21C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21C0)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)]
    public PlayerIns Base;

    [FieldOffset(0x21A0)]
    public PlayerGameData* PlayerGameData;

    [FieldOffset(0x21A8)]
    public ulong Unk_21A8;

    [FieldOffset(0x21B0)]
    public byte Unk_21B0;

    [FieldOffset(0x21B1)]
    public byte Unk_21B1;

    [FieldOffset(0x21B4)]
    public uint Unk_21B4;

    [FieldOffset(0x21B8)]
    public float Unk_21B8;

    [FieldOffset(0x21BC)]
    public byte Unk_21BC;
}
