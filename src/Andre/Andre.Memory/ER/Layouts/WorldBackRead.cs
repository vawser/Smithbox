using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBackRead</summary>
[GameClass("CS::WorldBackRead", Vtable = 0x2A81490, Size = 0x3DC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3DC0)]
public unsafe struct WorldBackRead
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x1F08)]
    public ulong Unk_1F08;

    [FieldOffset(0x3DA8)]
    public ulong Unk_3DA8;

    [FieldOffset(0x3DB0)]
    public ulong Unk_3DB0;
}
