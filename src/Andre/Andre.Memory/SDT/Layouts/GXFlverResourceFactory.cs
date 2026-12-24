using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXFlverResourceFactory. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverResourceFactory", Vtable = 0x3243DF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GXFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXModelResourceFactory Base;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
