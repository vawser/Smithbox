using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjObjImp</summary>
[GameClass("NS_SPRJ::SprjObjImp", Vtable = 0x2B372D8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SprjObjImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
