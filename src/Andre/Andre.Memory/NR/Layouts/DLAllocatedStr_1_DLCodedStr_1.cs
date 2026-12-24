using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLTX::DLAllocatedStr&lt;1,DLTX::DLCodedStr&lt;1&gt; &gt;</summary>
[GameClass("DLTX::DLAllocatedStr<1,DLTX::DLCodedStr<1> >", Vtable = 0x2BDA010, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DLAllocatedStr_1_DLCodedStr_1
{
    [FieldOffset(0x0)] public DLCodedStr_1 Base;
    [FieldOffset(0x1E)] public byte Unk_1E;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
