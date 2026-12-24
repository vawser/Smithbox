using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldWaypointManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldWaypointManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct CSWorldWaypointManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0x104)]
    public byte Unk_104;

    [FieldOffset(0x110)]
    public byte Unk_110;

    [FieldOffset(0x111)]
    public byte Unk_111;

    [FieldOffset(0x112)]
    public byte Unk_112;

    [FieldOffset(0x114)]
    public float Unk_114;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x160)]
    public ulong Unk_160;
}
