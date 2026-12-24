using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgFgEgtIns</summary>
[GameClass("NS_SPRJ::FrpgFgEgtIns", Vtable = 0x2A16078, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgFgEgtIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public nint Unk_8;
}
