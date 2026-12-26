using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FdpStageDebugImp. Draws debug shapes and texts over the picture</summary>
[GameClass("NS_SPRJ::FdpStageDebugImp", Vtable = 0x2A9B968, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct FdpStageDebugImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("C1F5F0 sets 720; C22E30 stores the width of the picture from the draw system; C24230 turns the mouse position into a ray with it")]
    public float ScreenWidth;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("C1F5F0 sets 1080; C22E30 stores the height of the picture from the draw system; C24230 turns the mouse position into a ray with it")]
    public float ScreenHeight;

    /// <summary>Place of the camera.</summary>
    [FieldOffset(0x60)]
    [Source("C22E30 stores its argument, C24230 takes it as the start of the ray through the mouse position")]
    public fixed float CameraPosition[3];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Start of the points that can be picked with the mouse.</summary>
    [FieldOffset(0x78)]
    [Source("C264B0 fills it each frame with entries of 480h bytes, C24560 goes through them")]
    public nint Points;

    /// <summary>End of the points.</summary>
    [FieldOffset(0x80)]
    [Source("C264B0 adds a point here")]
    public nint PointsEnd;

    /// <summary>End of the memory of the points.</summary>
    [FieldOffset(0x88)]
    [Source("C264B0 makes the vector larger when PointsEnd reaches it")]
    public nint PointsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Start of the points in the list on the screen.</summary>
    [FieldOffset(0x98)]
    [Source("C24560 fills it with pointers to the points that pass the category filter")]
    public nint ShownPoints;

    /// <summary>End of the points in the list.</summary>
    [FieldOffset(0xA0)]
    [Source("C24560 adds a pointer here")]
    public nint ShownPointsEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0xA8)]
    [Source("C24560 makes the vector larger when ShownPointsEnd reaches it")]
    public nint ShownPointsCapacityEnd;

    /// <summary>Index of the selected point in ShownPoints.</summary>
    [FieldOffset(0xB0)]
    [Source("C21790 returns the place of this entry of ShownPoints, C23360 moves it up and down")]
    public int SelectedIndex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C260F0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::FdpStageDebugImp+C8; compared with NS_SPRJ::FdpStageDebugImp+C8; compared with argument rdx.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::FdpStageDebugImp+C0; compared with argument rdx; compared with a calculation with NS_SPRJ::FdpStageDebugImp+C0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Category of points that are listed, 0 to 5; -1 for all.</summary>
    [FieldOffset(0xD8)]
    [Source("C24560 only lists points of this category, and all at -1; C23B30 changes it, its text says CategoryFilterCtrl")]
    public int CategoryFilter;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt32); passed as rcx to 488080; passed as rcx to 123500.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Points can be picked with the mouse.</summary>
    [FieldOffset(0xE8)]
    [Source("constructor C1F5F0 reads it from the setting StageDebug.DbgMenuMouseSelect; C23360 does nothing without it")]
    public bool IsMouseSelectEnabled;

    /// <summary>Mode of the mouse tool, 0 or 1; -1 for off.</summary>
    [FieldOffset(0xEC)]
    [Source("C23BE0 changes it, its text says DebugMode; C23360 stops at -1")]
    public int DebugMode;

    /// <summary>Points far away can be picked too.</summary>
    [FieldOffset(0x120)]
    [Source("debug menu C21030 says Far Point Select; C24230 then makes the ray 10000 long and not 100")]
    public bool IsFarPointSelected;

    /// <summary>All points are drawn.</summary>
    [FieldOffset(0x121)]
    [Source("debug menu C21030 says Show Points; C24CC0 then draws them all")]
    public bool IsAllPointsShown;
}
