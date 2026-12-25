using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoManager. Debug handles for moving, turning and scaling things in the 3D view</summary>
[GameClass("Gsv::GsvGizmoManager", Vtable = 0x2B85838, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GsvGizmoManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>True if the handles are updated and drawn</summary>
    [FieldOffset(0x8)]
    [Source("constructor BC19E0 sets it; BC1CE0 and BC23B0 do nothing without it")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    /// <summary>Pick controller in use, as an index of ControllersBegin; -1 for none</summary>
    [FieldOffset(0xC)]
    [Source("BC23B0 sets it to an entry of SelectedIndices or -1, and uses it as an index of ControllersBegin")]
    public int ActiveIndex;

    /// <summary>Allocator of the list of picked controllers</summary>
    [FieldOffset(0x10)]
    [Source("BC3AD0 adds an index through the vector that starts here")]
    public nint SelectedIndicesAllocator;

    /// <summary>Indices of the picked controllers, 4 bytes each</summary>
    [FieldOffset(0x18)]
    [Source("BC3260 looks an index up in it; BC23B0 empties it on a click beside everything")]
    public nint SelectedIndicesBegin;

    /// <summary>End of the entries in SelectedIndicesBegin</summary>
    [FieldOffset(0x20)]
    [Source("BC23B0 takes two or more entries as a multiple selection")]
    public nint SelectedIndicesEnd;

    /// <summary>End of the memory of SelectedIndicesBegin</summary>
    [FieldOffset(0x28)]
    [Source("BC3AD0 enlarges the list when the end reaches it")]
    public nint SelectedIndicesCapacityEnd;

    /// <summary>Entry of HoveredIndicesBegin that is in use; -1 for none</summary>
    [FieldOffset(0x30)]
    [Source("BC23B0 moves it on by one on each step through things behind each other, and wraps it at the end of HoveredIndices")]
    public int HoveredPosition;

    /// <summary>Allocator of the list of controllers under the mouse</summary>
    [FieldOffset(0x38)]
    [Source("BC23B0 passes it as the head of the vector when it enlarges the list")]
    public nint HoveredIndicesAllocator;

    /// <summary>Indices of the controllers under the mouse, 4 bytes each</summary>
    [FieldOffset(0x40)]
    [Source("BC23B0 fills it with the controllers under the mouse and marks each at C1; BC1CE0 draws them")]
    public nint HoveredIndicesBegin;

    /// <summary>End of the entries in HoveredIndicesBegin</summary>
    [FieldOffset(0x48)]
    [Source("BC23B0 sets it back to the start before it fills the list")]
    public nint HoveredIndicesEnd;

    /// <summary>End of the memory of HoveredIndicesBegin</summary>
    [FieldOffset(0x50)]
    [Source("BC23B0 enlarges the list when the end reaches it")]
    public nint HoveredIndicesCapacityEnd;

    [FieldOffset(0x58)]
    public GsvGizmoMultiSelectPickController* GsvGizmoMultiSelectPickController;

    [FieldOffset(0x60)]
    public GsvGizmoMultiSelectPickController* GsvGizmoMultiSelectPickController_60;

    /// <summary>Handle in use: 1 moving, 2 turning, 3 scaling</summary>
    [FieldOffset(0x68)]
    [Source("BC3380 draws with Translation for 1, Rotation for 2 and Scale for 3; BC35E0 uses the same numbers")]
    public int Mode;

    /// <summary>Camera the handles are seen through</summary>
    [FieldOffset(0x70)]
    [Source("BC2324 stores its argument and hands it to all pick controllers")]
    public GXCamera* Camera;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of Gsv::GsvGizmoManager+88.</summary>
    [FieldOffset(0x88)]
    public GsvGizmoManager_88* Unk_88;

    /// <summary>The handle for moving</summary>
    [FieldOffset(0x90)]
    [Source("BC2130 makes it, BC1D80 frees it")]
    public GsvGizmoTranslation* Translation;

    /// <summary>The handle for turning</summary>
    [FieldOffset(0x98)]
    [Source("BC2130 makes it, BC1D80 frees it; BC3380 uses it for mode 2")]
    public GsvGizmoRotation* Rotation;

    /// <summary>The handle for scaling</summary>
    [FieldOffset(0xA0)]
    [Source("BC2130 makes it, BC1D80 frees it; BC3380 uses it for mode 3")]
    public GsvGizmoScale* Scale;

    /// <summary>Mouse input for the handles</summary>
    [FieldOffset(0xA8)]
    [Source("BC2130 makes it, BC1D80 frees it; BC23B0 asks it for clicks")]
    public GsvGizmoMouseInput* MouseInput;

    /// <summary>Allocator of the list of pick controllers</summary>
    [FieldOffset(0xB0)]
    [Source("destructor BC1BE0 frees the list through it")]
    public nint ControllersAllocator;

    /// <summary>Pick controllers, 8 bytes each</summary>
    [FieldOffset(0xB8)]
    [Source("BC23B0 walks the controllers from it")]
    public nint ControllersBegin;

    /// <summary>End of the entries in ControllersBegin</summary>
    [FieldOffset(0xC0)]
    [Source("BC23B0 stops at it; BC1D80 sets it back to the start")]
    public nint ControllersEnd;

    /// <summary>End of the memory of ControllersBegin</summary>
    [FieldOffset(0xC8)]
    [Source("destructor BC1BE0 clears it with the other two pointers of the list")]
    public nint ControllersCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD0)]
    public byte Unk_D0;

    /// <summary>Pick controller for several things at once</summary>
    [FieldOffset(0xD8)]
    [Source("BC2130 makes it, BC1D80 frees it")]
    public GsvGizmoMultiSelectPickController* MultiSelectController;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE0)]
    public ushort Unk_E0;
}
