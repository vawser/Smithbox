using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLAllocatedStr&lt;1&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLAllocatedStr<1>", Vtable = 0x2945518)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLAllocatedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
