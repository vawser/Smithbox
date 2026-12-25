using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::LuaRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::LuaRepositoryImp", Vtable = 0x2CA7928)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct LuaRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
