using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GestureEquipViewModel</summary>
[GameClass("CS::GestureEquipViewModel", Vtable = 0x2C482A8, Size = 0x3690)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3690)]
public unsafe struct GestureEquipViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    [FieldOffset(0x10)]
    public MenuGestureInfoList MenuGestureInfoList;

    [FieldOffset(0x1228)]
    public MenuGestureInfoList MenuGestureInfoList_1228;

    [FieldOffset(0x2440)]
    public MenuGestureInfoList MenuGestureInfoList_2440;

    /// <summary>vtable of an embedded CS::MenuListener&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3660)]
    public nint MenuListener_int;

    /// <summary>vtable of an embedded CS::MenuListener&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3678)]
    public nint MenuListener_int_3678;
}
