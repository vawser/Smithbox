using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::Step&lt;NS_SPRJ::PrefetchFileStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::Step<NS_SPRJ::PrefetchFileStep>", Vtable = 0x2A41C38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct Step_PrefetchFileStep
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x1C)]
    public byte Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
