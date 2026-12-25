using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSResidentTalkFileManImp. Talk files that stay loaded all the time</summary>
[GameClass("CS::CSResidentTalkFileManImp", Vtable = 0x2CDD6A8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSResidentTalkFileMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The talk scripts.</summary>
    [FieldOffset(0x8)]
    [Source("constructor FCC860 loads it, FCCD50 tells CSWorldDynamicTalk whether it is ready, destructor FCCAF0 gives it back")]
    public nint TalkFile;

    /// <summary>Names for the talk scripts, for debugging.</summary>
    [FieldOffset(0x10)]
    [Source("constructor FCC860 loads it from TestData:/edd/, an eddbnd file")]
    public nint DebugNameFile;
}
