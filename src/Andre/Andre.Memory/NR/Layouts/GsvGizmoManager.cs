using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>Gsv::GsvGizmoManager. Debug handles for moving, turning and scaling things in the 3D view</summary>
[GameClass("Gsv::GsvGizmoManager", Vtable = 0x2C98720, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GsvGizmoManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>True if the handles are updated and drawn</summary>
    [FieldOffset(0x8)]
    [Source("constructor D01640 sets it; D018D0 does nothing without it")]
    public bool IsEnabled;

    /// <summary>Pick controller in use, as an index of ControllersBegin; -1 for none</summary>
    [FieldOffset(0xC)]
    [Source("D01FD0 sets it to the index of a controller under the mouse and tests the controllers against it")]
    public int ActiveIndex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 8DE380.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Indices of the picked controllers, 4 bytes each</summary>
    [FieldOffset(0x18)]
    [Source("D01FD0 empties the list on a click beside everything")]
    public nint SelectedIndicesBegin;

    /// <summary>End of the entries in SelectedIndicesBegin</summary>
    [FieldOffset(0x20)]
    [Source("D01FD0 sets it back to the start to empty the list")]
    public nint SelectedIndicesEnd;

    /// <summary>Entry of HoveredIndicesBegin that is in use; -1 for none</summary>
    [FieldOffset(0x30)]
    [Source("D01FD0 stores the entry of the list that is ActiveIndex")]
    public int HoveredPosition;

    /// <summary>Allocator of the list of controllers under the mouse</summary>
    [FieldOffset(0x38)]
    [Source("D01FD0 passes it as the head of the vector when it enlarges the list")]
    public nint HoveredIndicesAllocator;

    /// <summary>Indices of the controllers under the mouse, 4 bytes each</summary>
    [FieldOffset(0x40)]
    [Source("D01FD0 fills it with the controllers under the mouse")]
    public nint HoveredIndicesBegin;

    /// <summary>End of the entries in HoveredIndicesBegin</summary>
    [FieldOffset(0x48)]
    [Source("D01FD0 sets it back to the start before it fills the list")]
    public nint HoveredIndicesEnd;

    /// <summary>End of the memory of HoveredIndicesBegin</summary>
    [FieldOffset(0x50)]
    [Source("D01FD0 enlarges the list when the end reaches it")]
    public nint HoveredIndicesCapacityEnd;

    /// <summary>Not named yet. Seen: passed as r8 to 7425E74.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Handle in use: 1 moving, 2 turning, 3 scaling</summary>
    [FieldOffset(0x68)]
    [Source("D02EF4 picks Rotation for 2 and Scale for 3")]
    public int Mode;

    /// <summary>Camera the handles are seen through</summary>
    [FieldOffset(0x70)]
    [Source("D01BA0 stores its argument, the gizmo camera of StageRend (E154C7), and hands it to all pick controllers")]
    public GXCamera* Camera;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>
    /// The handle for moving<br/>
    /// Points to a Gsv::GsvGizmoTranslation<br/>
    /// </summary>
    [FieldOffset(0x90)]
    [Source("D01C40 makes it, D01950 frees it")]
    public nint Translation;

    /// <summary>The handle for turning</summary>
    [FieldOffset(0x98)]
    [Source("D01C40 makes it, D01950 frees it; D02EF4 uses it for mode 2")]
    public GsvGizmoRotation* Rotation;

    /// <summary>
    /// The handle for scaling<br/>
    /// Points to a Gsv::GsvGizmoScale<br/>
    /// </summary>
    [FieldOffset(0xA0)]
    [Source("D01C40 makes it, D01950 frees it; D02EF4 uses it for mode 3")]
    public nint Scale;

    /// <summary>
    /// Mouse input for the handles<br/>
    /// Points to a Gsv::GsvGizmoMouseInput<br/>
    /// </summary>
    [FieldOffset(0xA8)]
    [Source("D01C40 makes it, D01950 frees it; D02EF4 passes it to the handle in use")]
    public nint MouseInput;

    /// <summary>Allocator of the list of pick controllers</summary>
    [FieldOffset(0xB0)]
    [Source("destructor D01800 frees the list through it")]
    public nint ControllersAllocator;

    /// <summary>Pick controllers, 8 bytes each</summary>
    [FieldOffset(0xB8)]
    [Source("D01BA0 walks the controllers from it and gives each the camera")]
    public nint ControllersBegin;

    /// <summary>End of the entries in ControllersBegin</summary>
    [FieldOffset(0xC0)]
    [Source("D01BA0 stops at it; D01950 sets it back to the start")]
    public nint ControllersEnd;

    /// <summary>End of the memory of ControllersBegin</summary>
    [FieldOffset(0xC8)]
    [Source("destructor D01800 clears it with the other two pointers of the list")]
    public nint ControllersCapacityEnd;

    /// <summary>Pick controller for several things at once</summary>
    [FieldOffset(0xD8)]
    [Source("D01C40 makes it, D01950 frees it")]
    public GsvGizmoMultiSelectPickController* MultiSelectController;
}
