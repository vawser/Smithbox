using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4FileManager. Its size isn't known: the struct ends at the last field found. Global pointer to the file manager under the name of its base class; the same object as CSFileImp</summary>
[GameClass("FD4FileManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32)]
public unsafe struct FD4FileManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("file look-up goes through it")]
    public CSFileRepository* FileRepository;

    /// <summary>Not named yet. Seen: points to an object: reads its +A0 (UInt64); points to an object: reads its +A8 (UInt64); passed as rcx to 2662DB0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("the patch steps count failures and compare with it; negative means no limit")]
    public int DevpatchRetryLimit;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x30)]
    public ushort Unk_30;
}
