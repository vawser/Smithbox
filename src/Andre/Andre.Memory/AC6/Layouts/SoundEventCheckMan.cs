using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SoundEventCheckManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SoundEventCheckManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x55)]
public unsafe struct SoundEventCheckMan
{
    /// <summary>Whether a list of test files was given</summary>
    [FieldOffset(0x54)]
    [Source("1B31550 sets it after it stores the file list")]
    public bool HasTestFiles;
}
