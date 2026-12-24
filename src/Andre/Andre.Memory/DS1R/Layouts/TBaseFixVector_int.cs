using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>EzMenu::Common::TBaseFixVector&lt;int&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EzMenu::Common::TBaseFixVector<int>", Vtable = 0x14F2058)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4D)]
public unsafe struct TBaseFixVector_int
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x24)]
    public byte Unk_24;

    /// <summary>vtable of an embedded EzMenu::Common::TBaseFixVector&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint TBaseFixVector_int_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x4C)]
    public byte Unk_4C;
}
