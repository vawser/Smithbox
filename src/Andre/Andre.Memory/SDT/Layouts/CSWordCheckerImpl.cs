using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSWordCheckerImpl. Checks names and messages for blocked words</summary>
[GameClass("NS_SPRJ::CSWordCheckerImpl", Vtable = 0x2B86998, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWordCheckerImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Word filter built from the blocked word list</summary>
    [FieldOffset(0x8)]
    [Source("built from the loaded word list (10647F0), asked for each check (1064540)")]
    public CSWordCheckerImpl_8* Filter;

    /// <summary>Loaded file with the blocked words</summary>
    [FieldOffset(0x10)]
    [Source("file load, waited for by STEP_Wait_forBootPhase4")]
    public nint WordListFile;
}
