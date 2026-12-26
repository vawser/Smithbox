using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrDockingWallSelector</summary>
[GameClass("NS_SPRJ::CSChrDockingWallSelector", Vtable = 0x2A80A90, Size = 0x260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct CSChrDockingWallSelector
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to 40A00000h.</summary>
    [FieldOffset(0xE4)]
    public ulong Unk_E4;

    /// <summary>Not named yet. Seen: set to 43340000h.</summary>
    [FieldOffset(0xEC)]
    public ulong Unk_EC;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xF4)]
    public ulong Unk_F4;

    /// <summary>Not named yet. Seen: set to 43340000h.</summary>
    [FieldOffset(0xFC)]
    public ulong Unk_FC;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B8C530.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: set to the result of B8F3A0; set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B8C530.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Not named yet. Seen: set to the result of B8F3A0; set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: set to 42D20000h.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Not named yet. Seen: set to 42340000h.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: set to 3F800000h.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: set to 41F00000h.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x220)]
    public ulong Unk_220;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x238)]
    public ulong Unk_238;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;
}
