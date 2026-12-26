using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODDataMakerGUI</summary>
[GameClass("GXSR::GXSLODDataMakerGUI", Vtable = 0x3266C30, Size = 0x1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
public unsafe struct GXSLODDataMakerGUI
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The maker this panel controls.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 3C3B10 stores it; 3C5660 calls the maker through it")]
    public GXSLODDataMaker* Owner;

    /// <summary>Which kind of billboard is made.</summary>
    [FieldOffset(0x18)]
    [Source("panel 3C4140 lists it as \"Type\"; 3C5660 passes it on")]
    public int BillboardType;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x24)]
    [Source("3C5660 passes it on to become the angle step of the meta data; default 90; 3C56F0 makes it divide 360 evenly, or 90 for the look camera kind")]
    public int AngleStep;

    /// <summary>Width and height of one capture, in pixels.</summary>
    [FieldOffset(0x30)]
    [Source("panel lists it as \"Element Size\", 8 to 256; 3C5660 passes it on to become the tile size of the meta data; starts at 128")]
    public int TileSize;

    [FieldOffset(0x34)]
    [Source("panel 3C4140 lists it as \"Direction Num\"; 3C54B0 copies it to AngleStep")]
    public int AngleStepChoice;

    /// <summary>In degrees.</summary>
    [FieldOffset(0x38)]
    [Source("panel 3C4140 lists it as \"Fade Start Angle\"; 3C5660 passes it on; starts at 5")]
    public int FadeStartAngle;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 124130.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0xD8)]
    [Source("3C4140 makes it, titled \".slod Maker\"")]
    public GUITweakerDialog* SlodDialog;

    /// <summary>Text field with the name of the .slod file.</summary>
    [FieldOffset(0xE0)]
    [Source("3C4140 makes it; 3C54E0 gives its text to the maker's export 2EC670")]
    public GUIEditBox* FileNameBox;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 124130.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    [Source("panel 3C4140 lists it as \"Projection\"")]
    public bool ShowsProjection;

    [FieldOffset(0x15A)]
    [Source("panel 3C4140 lists it as \"Preview\"")]
    public bool ShowsPreview;

    [FieldOffset(0x15D)]
    [Source("panel lists it as \"Padding\"; 3C5A90 copies it to the maker")]
    public bool UsesPadding;

    [FieldOffset(0x160)]
    [Source("panel lists it as \"Capture Resolution\"")]
    public fixed int CaptureResolution[2];

    [FieldOffset(0x168)]
    [Source("panel lists it as \"CopyToClipboard\"; 3C5B30 copies it to the maker")]
    public int CopiedTextureType;

    [FieldOffset(0x170)]
    public DLAllocatedStr_1 DLAllocatedStr_1;

    [FieldOffset(0x1A0)]
    [Source("panel lists it as \"CamDist\"; 3C5CB0 copies it to the maker; starts at 0.5")]
    public float CameraDistance;

    [FieldOffset(0x1C4)]
    [Source("panel lists it as \"Camera\"; starts at -1")]
    public int CameraIndex;

    [FieldOffset(0x1C8)]
    [Source("3C49E0 makes it, titled \"ProxyTex Maker\"")]
    public GUITweakerDialog* ProxyTexDialog;

    [FieldOffset(0x1D0)]
    [Source("3C49E0 makes it for \"OutputPath\"; 3C57E0 reads its text")]
    public GUIEditBox* OutputPathBox;
}
