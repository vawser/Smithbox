using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4FileManager. Its size isn't known: the struct ends at the last field found. Global pointer to the file manager under the name of its base class; the same object as CSFileImp</summary>
[GameClass("FD4FileManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32)]
public unsafe struct FD4FileManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("27D5F80 looks files up through it")]
    public CSFileRepository* FileRepository;

    /// <summary>Not named yet. Seen: points to an object: reads its +B0 (UInt64); points to an object: reads its +A8 (UInt64).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("the patch steps 27E0130, 27E1740 and 27E1B90 read it; 27E0130 skips the comparison when it is negative")]
    public int DevpatchRetryLimit;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public ushort Unk_30;
}
