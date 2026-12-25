using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFileImp. File manager of the game: loads files and keeps them while they are used</summary>
[GameClass("CS::CSFileImp", Vtable = 0x2BDC638, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFileImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("constructor 27D6920 takes it from the seed or has the repository made")]
    public CSFileRepository* FileRepository;

    /// <summary>The repository made by the base class; null if the game supplied its own</summary>
    [FieldOffset(0x10)]
    [Source("constructor 27D6920 makes it only if FileRepository is still null")]
    public nint OwnFileRepository;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 8 of CS::CSFileImp+18.</summary>
    [FieldOffset(0x18)]
    public CSFileImp_18* Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 215CDB0; passed as rcx to virtual 8 of CS::CSFileImp+20.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("constructor 27D6920 takes it from the seed; the patch steps 27E0130, 27E1740 and 27E1B90 read it; 27E0130 skips the comparison when it is negative")]
    public int DevpatchRetryLimit;

    /// <summary>Not named yet. Seen: passed as rcx to 48D8E5; tested for 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>The worker thread that turns loaded files into resources</summary>
    [FieldOffset(0x40)]
    [Source("constructor 193E90 makes it with 1DAC50; destructor 194470 frees it")]
    public LoadProcessWorkers* LoadProcessWorkers;

    /// <summary>Not named yet. Seen: returned by 194760; passed as rdx to 1093A72; passed as xmm0 to 1093A72.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
