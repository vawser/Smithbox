using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4FileManager. Its size isn't known: the struct ends at the last field found. Global pointer to the file manager under the name of its base class; the same object as SprjFileImp</summary>
[GameClass("FD4FileManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32)]
public unsafe struct FD4FileManager
{
    /// <summary>Not named yet. Seen: returned by 2605F30; passed as xmm0 to 19DD420; asked for through 2605F30 by AB2C30.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("25E35F0: file look-up goes through it")]
    public CSFileRepository* FileRepository;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); points to an object: reads its +98 (UInt64); passed as rcx to 25F78C0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("25F4560 and 25F57D0, the patch steps, count failures and compare with it; negative means no limit")]
    public int DevpatchRetryLimit;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x30)]
    public ushort Unk_30;
}
