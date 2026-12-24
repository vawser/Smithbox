using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLTX::DLHybridStr&lt;1,7,DLTX::DLCodedStr&lt;1&gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLHybridStr<1,7,DLTX::DLCodedStr<1> >", Vtable = 0x2BDAD70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLHybridStr_1_7_DLCodedStr_1
{
    [FieldOffset(0x0)] public DLCodedStr_1 Base;
    [FieldOffset(0x1E)] public byte Unk_1E;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
