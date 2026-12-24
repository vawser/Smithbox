using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetworkUserManagerImp. The signed-in user of the platform's network</summary>
[GameClass("CS::CSNetworkUserManagerImp", Vtable = 0x2CA1C60, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSNetworkUserManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First half of the user's online ID.</summary>
    [FieldOffset(0x8)]
    [Source("88AC30 copies these 16 bytes as the player's own ID")]
    public ulong UserId;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x70)]
    [Source("index into the table of result codes in DEC690: 0 and 1 are 2001 and 2000, 2 is 1000, the rest are errors of 3000 and up")]
    public int UserServiceState;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;
}
