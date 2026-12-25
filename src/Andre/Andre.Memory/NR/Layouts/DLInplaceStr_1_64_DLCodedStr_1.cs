using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;</summary>
[GameClass("DLTX::DLInplaceStr<1,64,DLTX::DLCodedStr<1> >", Vtable = 0x2C307B0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct DLInplaceStr_1_64_DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;
}
