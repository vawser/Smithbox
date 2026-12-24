using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlverResourceFactory</summary>
[GameClass("CS::CSFlverResourceFactory", Vtable = 0x2B74940, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
