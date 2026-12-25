using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiNvmRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded navmeshes</summary>
[GameClass("CS::CSHkAiNvmRepositoryImp", Vtable = 0x2C99430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiNvmRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded navmeshes by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor D32500 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
