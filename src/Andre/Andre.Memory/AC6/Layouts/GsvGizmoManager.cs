using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoManager. Its size isn't known: the struct ends at the last field found. Debug handles for moving, turning and scaling things in the 3D view</summary>
[GameClass("Gsv::GsvGizmoManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE2)]
public unsafe struct GsvGizmoManager
{
    /// <summary>True if the handles are updated and drawn</summary>
    [FieldOffset(0x8)]
    [Source("constructor 13C8550 sets it; 13C8E00 and 13CA8B0 do nothing without it")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    /// <summary>Pick controller in use, as an index of ControllersBegin; -1 for none</summary>
    [FieldOffset(0xC)]
    [Source("13CA8B0 sets it on a click to the nearest controller under the mouse, or keeps LastController if that is among them, and uses it as an index of ControllersBegin; -1 when there is none")]
    public int ActiveIndex;

    /// <summary>Allocator of the list of picked controllers</summary>
    [FieldOffset(0x10)]
    [Source("7E11A0 adds an index through the vector that starts here")]
    public nint SelectedIndicesAllocator;

    /// <summary>Indices of the picked controllers, 4 bytes each</summary>
    [FieldOffset(0x18)]
    [Source("13CB7E0 looks an index up in it; 13CA8B0 empties it on a click beside everything")]
    public nint SelectedIndicesBegin;

    /// <summary>End of the entries in SelectedIndicesBegin</summary>
    [FieldOffset(0x20)]
    [Source("13CA8B0 takes two or more entries as a multiple selection")]
    public nint SelectedIndicesEnd;

    /// <summary>Entry of HoveredIndicesBegin that holds ActiveIndex; -1 for none</summary>
    [FieldOffset(0x30)]
    [Source("13CA8B0 stores the place at which it writes ActiveIndex into HoveredIndices; -1 before that")]
    public int HoveredPosition;

    /// <summary>Allocator of the list of controllers under the mouse</summary>
    [FieldOffset(0x38)]
    [Source("13CA8B0 passes it as the head of the vector when it enlarges the list")]
    public nint HoveredIndicesAllocator;

    /// <summary>Indices of the controllers under the mouse, 4 bytes each</summary>
    [FieldOffset(0x40)]
    [Source("13CA8B0 fills it with the controllers under the mouse and marks each at C1; 13C8E00 draws them")]
    public nint HoveredIndicesBegin;

    /// <summary>End of the entries in HoveredIndicesBegin</summary>
    [FieldOffset(0x48)]
    [Source("13CA8B0 sets it back to the start before it fills the list")]
    public nint HoveredIndicesEnd;

    /// <summary>End of the memory of HoveredIndicesBegin</summary>
    [FieldOffset(0x50)]
    [Source("13CA8B0 enlarges the list when the end reaches it")]
    public nint HoveredIndicesCapacityEnd;

    /// <summary>
    /// Pick controller the handle is shown for; null for none<br/>
    /// Points to a Gsv::GsvGizmoPickController<br/>
    /// </summary>
    [FieldOffset(0x58)]
    [Source("13CA8B0 stores the controller of ActiveIndex here, or MultiSelectController when two or more are picked; 13C8E00 draws the handle for it")]
    public nint CurrentController;

    /// <summary>
    /// CurrentController of the update before<br/>
    /// Points to a Gsv::GsvGizmoPickController<br/>
    /// </summary>
    [FieldOffset(0x60)]
    [Source("13CA8B0 copies CurrentController here at its end and looks for it among the clicked controllers in the next update")]
    public nint LastController;

    /// <summary>Handle in use: 1 moving, 2 turning, 3 scaling</summary>
    [FieldOffset(0x68)]
    [Source("13CB990 draws with Translation for 1, Rotation for 2 and Scale for 3; 13CBC00 uses the same numbers")]
    public int Mode;

    /// <summary>Camera the handles are seen through</summary>
    [FieldOffset(0x70)]
    [Source("13C94C0 stores its argument and hands it to all pick controllers")]
    public GXCamera* Camera;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 13C7AA0.</summary>
    [FieldOffset(0x88)]
    public GsvGizmoManager_88* Unk_88;

    /// <summary>The handle for moving</summary>
    [FieldOffset(0x90)]
    [Source("13C9250 makes it, 13C8EA0 frees it")]
    public GsvGizmoTranslation* Translation;

    /// <summary>The handle for turning</summary>
    [FieldOffset(0x98)]
    [Source("13C9250 makes it, 13C8EA0 frees it; 13CB990 uses it for mode 2")]
    public GsvGizmoRotation* Rotation;

    /// <summary>The handle for scaling</summary>
    [FieldOffset(0xA0)]
    [Source("13C9250 makes it, 13C8EA0 frees it; 13CB990 uses it for mode 3")]
    public GsvGizmoScale* Scale;

    /// <summary>Mouse input for the handles</summary>
    [FieldOffset(0xA8)]
    [Source("13C9250 makes it, 13C8EA0 frees it; 13CA8B0 asks it for clicks")]
    public GsvGizmoMouseInput* MouseInput;

    /// <summary>Allocator of the list of pick controllers</summary>
    [FieldOffset(0xB0)]
    [Source("constructor 13C8550 builds the list here")]
    public nint ControllersAllocator;

    /// <summary>Pick controllers, 8 bytes each</summary>
    [FieldOffset(0xB8)]
    [Source("13CA8B0 walks the controllers from it")]
    public nint ControllersBegin;

    /// <summary>End of the entries in ControllersBegin</summary>
    [FieldOffset(0xC0)]
    [Source("13CA8B0 stops at it; 13C8EA0 sets it back to the start")]
    public nint ControllersEnd;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD0)]
    public byte Unk_D0;

    /// <summary>Pick controller for several things at once</summary>
    [FieldOffset(0xD8)]
    [Source("13C9250 makes it, 13C8EA0 frees it")]
    public GsvGizmoMultiSelectPickController* MultiSelectController;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE0)]
    public byte Unk_E0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE1)]
    public byte Unk_E1;
}
