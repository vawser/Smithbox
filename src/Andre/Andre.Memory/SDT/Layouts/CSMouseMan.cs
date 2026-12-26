using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMouseManImp. Its size isn't known: the struct ends at the last field found. Hides, locks and reads the mouse pointer</summary>
[GameClass("NS_SPRJ::CSMouseManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x26)]
public unsafe struct CSMouseMan
{
    /// <summary>True to keep putting the hidden pointer back into the middle of the window</summary>
    [FieldOffset(0x0)]
    [Source("11E3A80 leaves the pointer alone while it is clear")]
    public bool IsCenteringEnabled;

    /// <summary>True to hide the pointer when no menu needs it</summary>
    [FieldOffset(0x2)]
    [Source("11E3CA0 shows the pointer all the time while it is clear")]
    public bool IsHidingEnabled;

    /// <summary>True while the pointer is visible</summary>
    [FieldOffset(0x3)]
    [Source("11E3CA0 stores here what it told Win32: 1 after the call was made to show the pointer, 0 after hiding it; 11E3A80 only centres the pointer while it is 0")]
    public bool IsPointerShown;

    /// <summary>Seconds until the pointer is hidden in menus</summary>
    [FieldOffset(0x4)]
    [Source("11E3CA0 lowers it by the frame time and sets it to HideDelay when the mouse moves")]
    public float HideTimer;

    /// <summary>Seconds without movement until the pointer is hidden</summary>
    [FieldOffset(0x8)]
    [Source("11E3CA0 copies it to HideTimer when the mouse moves")]
    public float HideDelay;

    /// <summary>Factor for the whole mouse camera movement</summary>
    [FieldOffset(0xC)]
    [Source("11E3640 multiplies the result by it")]
    public float CameraSpeed;

    /// <summary>Factor for the sensitivity setting</summary>
    [FieldOffset(0x10)]
    [Source("11E3640 multiplies CSPcKeyConfigImp.MouseSensitivity by it")]
    public float SensitivityScale;

    /// <summary>Least sensitivity, so that the setting 0 still moves the camera</summary>
    [FieldOffset(0x14)]
    [Source("11E3640 uses it when the product is smaller")]
    public float MinSensitivity;

    /// <summary>Seconds the pointer has been hidden, at most 0.5; from then on it is kept in the middle of the window</summary>
    [FieldOffset(0x18)]
    [Source("11E3A80 adds the frame time while the pointer is hidden and clears it otherwise; over 0.5 it stays at 0.5 and the pointer is put into the middle of the window every frame")]
    public float CenterTimer;

    /// <summary>Horizontal pointer position on the screen in the last frame</summary>
    [FieldOffset(0x1C)]
    [Source("11E3940 compares it with the position from Win32 and stores the new one")]
    public int PointerX;

    /// <summary>Vertical pointer position on the screen in the last frame</summary>
    [FieldOffset(0x20)]
    [Source("11E3940 compares it with the position from Win32 and stores the new one")]
    public int PointerY;

    /// <summary>True in frames where the pointer moved</summary>
    [FieldOffset(0x24)]
    [Source("11E3940 sets it when the position changed; 11E3840 returns it to the menus")]
    public bool IsMoved;

    /// <summary>True while the pointer is inside the window</summary>
    [FieldOffset(0x25)]
    [Source("11E3940 compares the position with the client area of the window and stores the result")]
    public bool IsPointerInWindow;
}
