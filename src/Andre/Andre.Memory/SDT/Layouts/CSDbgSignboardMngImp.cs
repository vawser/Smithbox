using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgSignboardMngImp. Its size isn't known: the struct ends at the last field found. Debug: signboards with notes in the world, read from a file in testdata:/signboard</summary>
[GameClass("NS_SPRJ::CSDbgSignboardMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSDbgSignboardMngImp
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>First signboard, 0x150 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("C2D340 reads the items of the file into it (C2E730)")]
    public nint Signboards;

    /// <summary>End of the used signboards</summary>
    [FieldOffset(0x10)]
    [Source("C2E730 goes on by 0x150 for a new one")]
    public nint SignboardsEnd;

    /// <summary>End of the memory at Signboards</summary>
    [FieldOffset(0x18)]
    [Source("C2E730 makes the list larger when the end reaches it")]
    public nint SignboardsCapacity;

    /// <summary>File the signboards are read from</summary>
    [FieldOffset(0x20)]
    [Source("C2D210 stores the request for testdata:/signboard/%s.pwt and gives back the old one")]
    public nint File;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to C2C330.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to C2C330; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: passed as rdx to C2C330; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
