using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWordCheckerImpl. Checks names and messages for blocked words</summary>
[GameClass("CS::CSWordCheckerImpl", Vtable = 0x3ADB868, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWordCheckerImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Word filter built from the blocked word list</summary>
    [FieldOffset(0x8)]
    [Source("built from the loaded word list (150A0D0), asked for each check (1509CA0)")]
    public CSWordCheckerImpl_8* Filter;

    /// <summary>Loaded file with the blocked words</summary>
    [FieldOffset(0x10)]
    [Source("file load, waited for by STEP_Wait_forBootPhase4")]
    public nint WordListFile;
}
