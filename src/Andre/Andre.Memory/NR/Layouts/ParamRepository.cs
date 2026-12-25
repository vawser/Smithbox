using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ParamRepositoryImp. Holds the loaded params</summary>
[GameClass("CS::ParamRepositoryImp", Vtable = 0x2CADC50, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct ParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded params by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E68DF0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 6D9C43C.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 6D9C43C.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
