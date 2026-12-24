using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrRes</summary>
[GameClass("NS_SPRJ::ChrRes", Vtable = 0x2A26018, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
