using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::GenericListSelectDialog. Dialog with a list to choose from</summary>
[GameClass("AppMenu::GenericListSelectDialog", Vtable = 0x2AAFEC0, Size = 0x1228)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1228)]
public unsafe struct GenericListSelectDialog
{
    [FieldOffset(0x0)]
    public MenuWindow Base;

    /// <summary>Not named yet. Seen: address passed as rdx to C74110; address passed as rdx to C72280; tested for 0.</summary>
    [FieldOffset(0xAB8)]
    public ulong Unk_AB8;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt16); set to 0.</summary>
    [FieldOffset(0xAC8)]
    public ulong Unk_AC8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xAE0)]
    public ulong Unk_AE0;

    /// <summary>The list with its cursor and scroll position</summary>
    [FieldOffset(0xAF0)]
    [Source("C98050 hands it to the grid functions when it fills the list (also C8EB50, C78520)")]
    public GridControl List;

    [FieldOffset(0x11C8)]
    public SceneObjProxy SceneObjProxy;
}
