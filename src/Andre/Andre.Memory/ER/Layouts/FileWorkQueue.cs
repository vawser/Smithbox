using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFileRepository points to at 0xE0. It has no vtable, so the game doesn't tell its name. Ring of files that wait for the next step of their loading</summary>
[GameClass("CS::CSFileRepository+E0", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct FileWorkQueue
{
    /// <summary>Lock of the ring</summary>
    [FieldOffset(0x0)]
    [Source("2655F90 takes it around every use of the ring")]
    public DLPlainLightMutex Lock;

    /// <summary>Entry of the first file</summary>
    [FieldOffset(0x30)]
    [Source("2655F90 takes the file at it, and lowers it to put an unfinished file back")]
    public int FirstIndex;

    /// <summary>Entry behind the last file</summary>
    [FieldOffset(0x34)]
    [Source("2655F90 takes the ring as empty when FirstIndex equals it")]
    public int EndIndex;

    /// <summary>Number of entries in the ring</summary>
    [FieldOffset(0x38)]
    [Source("2655F90 wraps the index with it")]
    public int Capacity;

    /// <summary>Array of pointers to files</summary>
    [FieldOffset(0x40)]
    [Source("constructor 2656C40 allocates it; 2655F90 reads the files from it")]
    public nint Files;
}
