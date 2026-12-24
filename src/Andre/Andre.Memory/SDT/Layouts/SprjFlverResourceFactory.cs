using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFlverResourceFactory</summary>
[GameClass("NS_SPRJ::SprjFlverResourceFactory", Vtable = 0x2B538E8, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct SprjFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
