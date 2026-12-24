using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SoundEventCheckManImp. Its size isn't known: the struct ends at the last field found. Developer test that plays the sound events listed in text files (CSWwiseSoundTestStep)</summary>
[GameClass("CS::SoundEventCheckManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SoundEventCheckMan
{
    /// <summary>Whether a list of test files was given</summary>
    [FieldOffset(0x9)]
    [Source("F47BA0 sets it when it copies the list of names to +10; F47CA0 does nothing without it")]
    public bool HasTestFiles;

    /// <summary>Whether the test was started</summary>
    [FieldOffset(0xA)]
    [Source("F47C80 sets it, F47BD0 clears it; F47CA0 does nothing without it")]
    public bool IsRunning;

    /// <summary>Allocator of the list of test files</summary>
    [FieldOffset(0x10)]
    [Source("F47C02 passes it as the head of the vector")]
    public nint TestFilesAllocator;

    /// <summary>Start of the list of names of the test files</summary>
    [FieldOffset(0x18)]
    [Source("F47CA0 loads the first entry as \"wwise_testdata:/%s.txt\" and removes it when it can't be loaded")]
    public nint TestFilesBegin;

    /// <summary>End of the list of names</summary>
    [FieldOffset(0x20)]
    [Source("F47CA0 stops when it equals the start")]
    public nint TestFilesEnd;

    /// <summary>Test file being loaded or played</summary>
    [FieldOffset(0x30)]
    [Source("F47E3F stores the file CSFileImp loads; F47E6E waits until it is loaded")]
    public nint TestFile;
}
