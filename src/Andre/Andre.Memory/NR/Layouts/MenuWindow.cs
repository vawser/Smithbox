using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuWindow. Its size isn't known: the struct ends at the last field found. Base of every menu window</summary>
[GameClass("CS::MenuWindow", Vtable = 0x2C387B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDE8)]
public unsafe struct MenuWindow
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Menu id of this window; 0 for none</summary>
    [FieldOffset(0x180)]
    [Source("index into CSMenuManImp.MenuStates; 0 is skipped (78E250)")]
    public ushort MenuId;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x208)]
    public ulong Unk_208;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>True once the window was told to close</summary>
    [FieldOffset(0x5A0)]
    [Source("tested and set by the close function (78FEE0), after which the window takes no input (78E250)")]
    public bool IsClosing;

    [FieldOffset(0xC10)]
    public ulong Unk_C10;

    [FieldOffset(0xC18)]
    public ulong Unk_C18;

    /// <summary>True when the window took input in its last update</summary>
    [FieldOffset(0xC29)]
    [Source("the update stores here whether the window may take input this frame (78E672)")]
    public bool HasInput;

    [FieldOffset(0xC2A)]
    public byte Unk_C2A;

    [FieldOffset(0xC2B)]
    public byte Unk_C2B;

    /// <summary>vtable of an embedded CS::MenuSender&lt;void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xC30)]
    public nint MenuSender_void;

    /// <summary>vtable of an embedded CS::MenuSender&lt;void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xC90)]
    public nint MenuSender_void_C90;

    /// <summary>vtable of an embedded CS::MenuSender&lt;void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xCF0)]
    public nint MenuSender_void_CF0;

    [FieldOffset(0xD40)]
    public uint Unk_D40;

    /// <summary>vtable of an embedded CS::MenuSender&lt;void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD50)]
    public nint MenuSender_void_D50;

    [FieldOffset(0xDA0)]
    public uint Unk_DA0;

    [FieldOffset(0xDB0)]
    public ulong Unk_DB0;

    [FieldOffset(0xDB8)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
}
