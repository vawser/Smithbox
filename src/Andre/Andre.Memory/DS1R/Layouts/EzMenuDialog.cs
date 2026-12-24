using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>EzMenu::EzMenuDialog</summary>
[GameClass("EzMenu::EzMenuDialog", Vtable = 0x14F2098, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct EzMenuDialog
{
    [FieldOffset(0x0)]
    public MenuShapeHost Base;

    [FieldOffset(0x10)]
    public TBaseFixVector_EzMenuDlgObj TBaseFixVector_EzMenuDlgObj;

    /// <summary>vtable of an embedded EzMenu::Common::TVector&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint TVector_int;

    /// <summary>vtable of an embedded EzMenu::Common::TVector&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint TVector_int_90;

    [FieldOffset(0x100)]
    public TBaseFixVector_TRect_float TBaseFixVector_TRect_float;

    [FieldOffset(0x128)]
    public TBaseFixVector_TRect_float TBaseFixVector_TRect_float_128;

    [FieldOffset(0x150)]
    public TBaseFixVector_TRect_float TBaseFixVector_TRect_float_150;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public uint Unk_1E0;

    [FieldOffset(0x1E8)]
    public uint Unk_1E8;

    [FieldOffset(0x1F0)]
    public byte Unk_1F0;

    [FieldOffset(0x1F4)]
    public uint Unk_1F4;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
