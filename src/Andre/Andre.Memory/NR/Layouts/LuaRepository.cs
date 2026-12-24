using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::LuaRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::LuaRepositoryImp", Vtable = 0x2CA7928)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct LuaRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
}
