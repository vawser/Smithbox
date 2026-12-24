using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGxResourceRepository</summary>
[GameClass("NS_SPRJ::SprjGxResourceRepository", Vtable = 0x2B5BC08, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjGxResourceRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;
}
