using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFileImp. File manager of the game: loads files and keeps them while they are used</summary>
[GameClass("CS::CSFileImp", Vtable = 0x29D6800, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFileImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("file look-up, load and release go through it")]
    public CSFileRepository* FileRepository;

    /// <summary>The repository made by the base class; null if the game supplied its own</summary>
    [FieldOffset(0x10)]
    [Source("made here only if FileRepository is still null, then copied to it")]
    public nint OwnFileRepository;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public CSFileImp_18* Unk_18;

    /// <summary>Not named yet. Seen: set to the result of 2662DF0; points to an object: reads its +0 (UInt64); passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x20)]
    public CSFileImp_20* Unk_20;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("the patch steps count failures and compare with it; negative means no limit")]
    public int DevpatchRetryLimit;

    /// <summary>The worker threads that turn loaded files into resources</summary>
    [FieldOffset(0x40)]
    [Source("two workers made here with the names LoadProcess_M and LoadProcess_S")]
    public LoadProcessWorkers* LoadProcessWorkers;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
