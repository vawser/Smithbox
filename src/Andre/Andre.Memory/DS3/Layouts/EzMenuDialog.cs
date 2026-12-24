using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>EzMenu::EzMenuDialog</summary>
[GameClass("EzMenu::EzMenuDialog", Vtable = 0x3A71278, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct EzMenuDialog
{
    [FieldOffset(0x0)]
    public MenuShapeHost Base;

    [FieldOffset(0x10)]
    public TBaseFixVector_EzMenuDlgObj TBaseFixVector_EzMenuDlgObj;

    /// <summary>vtable of an embedded EzMenu::Common::TVector&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x60)]
    public nint TVector_int;

    /// <summary>vtable of an embedded EzMenu::Common::TVector&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x88)]
    public nint TVector_int_88;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public uint Unk_148;

    [FieldOffset(0x150)]
    public uint Unk_150;

    [FieldOffset(0x158)]
    public byte Unk_158;

    [FieldOffset(0x15C)]
    public uint Unk_15C;

    [FieldOffset(0x160)]
    public ulong Unk_160;
}
