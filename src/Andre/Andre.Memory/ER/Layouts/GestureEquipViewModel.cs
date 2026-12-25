using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GestureEquipViewModel</summary>
[GameClass("CS::GestureEquipViewModel", Vtable = 0x2AD7650, Size = 0x3090)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3090)]
public unsafe struct GestureEquipViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    [FieldOffset(0x10)]
    public MenuGestureInfoList MenuGestureInfoList;

    [FieldOffset(0x1028)]
    public MenuGestureInfoList MenuGestureInfoList_1028;

    [FieldOffset(0x2040)]
    public MenuGestureInfoList MenuGestureInfoList_2040;

    /// <summary>Gesture slot the player is changing, -1 for none</summary>
    [FieldOffset(0x3058)]
    [Source("-1 from the constructor; the listener at 3060 stores the slot and tests each gesture for it (860C40, 860D50); 90FA70 puts the main menu cursor back on it, 16 fields before the gestures")]
    public int SelectedSlot;

    /// <summary>vtable of an embedded CS::MenuListener&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3060)]
    public nint MenuListener_int;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x3068)]
    public GestureEquipViewModel* Unk_3068;

    /// <summary>vtable of an embedded CS::MenuListener&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3078)]
    public nint MenuListener_int_3078;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x3080)]
    public GestureEquipViewModel* Unk_3080;
}
