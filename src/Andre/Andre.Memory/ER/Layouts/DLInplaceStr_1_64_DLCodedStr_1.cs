using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLInplaceStr<1,64,DLTX::DLCodedStr<1> >", Vtable = 0x2A81C68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLInplaceStr_1_64_DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;
}
