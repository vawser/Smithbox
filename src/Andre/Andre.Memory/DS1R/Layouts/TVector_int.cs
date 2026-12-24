using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>EzMenu::Common::TVector&lt;int&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EzMenu::Common::TVector<int>", Vtable = 0x14F2068)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4D)]
public unsafe struct TVector_int
{
    [FieldOffset(0x0)]
    public TBaseFixVector_int Base;
}
