using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>EzMenu::Common::TBaseFixVector&lt;EzMenu::Common::TRect&lt;float&gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EzMenu::Common::TBaseFixVector<EzMenu::Common::TRect<float> >", Vtable = 0x13B24D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x25)]
public unsafe struct TBaseFixVector_TRect_float
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x24)]
    public byte Unk_24;
}
