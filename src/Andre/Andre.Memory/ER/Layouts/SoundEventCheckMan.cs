using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SoundEventCheckManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SoundEventCheckManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SoundEventCheckMan
{
    /// <summary>Whether a list of test files was given</summary>
    [FieldOffset(0x9)]
    [Source("E04B40 sets it after it stores the file list")]
    public bool HasTestFiles;

    /// <summary>Whether the test was started</summary>
    [FieldOffset(0xA)]
    [Source("E04BE9 sets it; E04B60 clears it")]
    public bool IsRunning;

    /// <summary>Allocator of the list of test files</summary>
    [FieldOffset(0x10)]
    [Source("E04B60 passes it to the clear of the vector at +18")]
    public nint TestFilesAllocator;

    /// <summary>Start of the list of names of the test files</summary>
    [FieldOffset(0x18)]
    [Source("E04B60 destroys the entries from here to +20")]
    public nint TestFilesBegin;

    /// <summary>End of the list of names of the test files</summary>
    [FieldOffset(0x20)]
    [Source("E04B60 sets it to the start when it empties the list")]
    public nint TestFilesEnd;

    /// <summary>Test file being loaded or played</summary>
    [FieldOffset(0x30)]
    [Source("E04B60 gives it back to the file manager")]
    public nint TestFile;
}
