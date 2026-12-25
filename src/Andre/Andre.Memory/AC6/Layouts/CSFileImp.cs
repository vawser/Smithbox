using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFileImp. File manager of the game: loads files and keeps them while they are used</summary>
[GameClass("CS::CSFileImp", Vtable = 0x3725A70, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFileImp
{
    [FieldOffset(0x0)]
    public FD4FileManager Base;

    /// <summary>Not named yet. Seen: returned by 3CE970 virtual CS::CSFileImp[48]; passed as rcx to 10AC345; tested for 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>The worker threads that turn loaded files into resources</summary>
    [FieldOffset(0x40)]
    [Source("42B8C0 makes the two workers in it; destructor 3CE460 frees it, virtual 50 (3CE9B0) returns it")]
    public LoadProcessWorkers* LoadProcessWorkers;
}
