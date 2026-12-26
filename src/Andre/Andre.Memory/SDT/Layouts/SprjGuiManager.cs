using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGuiManagerImp. Holds the debug interface of the game</summary>
[GameClass("NS_SPRJ::SprjGuiManagerImp", Vtable = 0x2B4E4B8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjGuiManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator for the debug interface<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("2607D60 stores it and hands it to the interface (F2A3E0)")]
    public nint Allocator;

    /// <summary>The debug interface with its windows</summary>
    [FieldOffset(0x10)]
    [Source("F2A3E0 makes it for 2607D60; drawn by 2607AF0")]
    public SprjGuiSystem* GuiSystem;

    /// <summary>Keyboard and mouse input of the debug interface</summary>
    [FieldOffset(0x18)]
    [Source("made in 2607D60; 2607A60 hands it the window messages")]
    public GuiInput* Input;

    /// <summary>True when the debug interface is drawn and takes input</summary>
    [FieldOffset(0x28)]
    [Source("2607AF0 draws nothing without it; 2607A20 sets it along with the flag of Input")]
    public bool IsVisible;
}
