using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuWindow. Its size isn't known: the struct ends at the last field found. Base of every menu window</summary>
[GameClass("CS::MenuWindow", Vtable = 0x2A98BD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA30)]
public unsafe struct MenuWindow
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public SceneObjProxy SceneObjProxy;

    /// <summary>Menu id of this window; 0xFFFF to use the one of its row in the menu window table</summary>
    [FieldOffset(0x180)]
    [Source("index into CSMenuManImp.MenuStates (746870, 742C60); at 0xFFFF the id comes from the table row the window class names")]
    public ushort MenuId;

    [FieldOffset(0x188)]
    public SceneObjProxy SceneObjProxy_188;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public ulong Unk_220;

    [FieldOffset(0x3B0)]
    public byte Unk_3B0;

    [FieldOffset(0x3B8)]
    public SceneObjProxy SceneObjProxy_3B8;

    [FieldOffset(0xA28)]
    public ulong Unk_A28;
}
