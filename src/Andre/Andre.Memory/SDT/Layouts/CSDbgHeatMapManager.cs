using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgHeatMapManagerImp. Developers' tool that draws a heat map over the world. Its debug menu page is called "Heat Map".</summary>
[GameClass("NS_SPRJ::CSDbgHeatMapManagerImp", Vtable = 0x2BB09D0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSDbgHeatMapManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The points of the map.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 113A120 makes it with 1139470")]
    public CSDbgHeatMapData* Data;

    /// <summary>The colours the map is drawn with.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 113A120 makes it with 113CC60")]
    public CSDbgHeatMapSetting* Setting;

    [FieldOffset(0x18)]
    [Source("constructor 113A120 makes it from the data and the settings")]
    public CSDbgHeatMapView* View;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 1139E30.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 1139E30; tested for 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rdx to 1139E30; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 1139E30.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as rcx to 1139E30; tested for 0; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: passed as rdx to 1139E30; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
