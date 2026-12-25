using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiNvvRepositoryImp</summary>
[GameClass("CS::CSHkAiNvvRepositoryImp", Vtable = 0x3AAED90, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiNvvRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: passed as rdx to 1408450 sets up or destroys CS::CSHkAiNvvResCapSeed; passed as r8 to 2923280.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
