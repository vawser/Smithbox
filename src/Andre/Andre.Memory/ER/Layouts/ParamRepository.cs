using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ParamRepositoryImp</summary>
[GameClass("CS::ParamRepositoryImp", Vtable = 0x2BB4AB8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct ParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: set to the result of D23A00; points to an object: reads its +0 (UInt64); passed as r9 to D23EC0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
