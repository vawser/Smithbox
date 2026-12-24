using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::LuaRepositoryImp</summary>
[GameClass("CS::LuaRepositoryImp", Vtable = 0x2BAA3A0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct LuaRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
