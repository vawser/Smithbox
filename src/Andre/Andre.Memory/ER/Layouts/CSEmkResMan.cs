using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkResManImp</summary>
[GameClass("CS::CSEmkResManImp", Vtable = 0x2BA7AE8, Size = 0x500)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x500)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>File with the event instruction definitions (test data).</summary>
    [FieldOffset(0x490)]
    [Source("CDF580 requests testdata:/event/common.emedf")]
    public nint CommonEmedfFile;

    /// <summary>Debug names for common.emevd (test data).</summary>
    [FieldOffset(0x498)]
    [Source("CDF580 requests testdata:/event/common.emeld")]
    public nint CommonEmeldFile;

    /// <summary>Events that run in every map.</summary>
    [FieldOffset(0x4A0)]
    [Source("CDF580 requests event:/common.emevd")]
    public nint CommonEmevdFile;

    /// <summary>Debug names for common_func.emevd (test data).</summary>
    [FieldOffset(0x4A8)]
    [Source("CDF580 requests testdata:/event/common_func.emeld")]
    public nint CommonFuncEmeldFile;

    /// <summary>Event templates that the maps share.</summary>
    [FieldOffset(0x4B0)]
    [Source("CDF580 requests event:/common_func.emevd")]
    public nint CommonFuncEmevdFile;

    [FieldOffset(0x4B8)]
    [Source("map allocator")]
    public nint AreaFilesAllocator;

    /// <summary>Head of the map from map area to its event files.</summary>
    [FieldOffset(0x4C0)]
    [Source("CDE680 requests event:/%s.emevd and its .emeld for a map area and adds both under the area's ID")]
    public nint AreaFilesHead;

    [FieldOffset(0x4C8)]
    [Source("map size beside its head")]
    public long AreaFilesCount;

    [FieldOffset(0x4D0)]
    [Source("map allocator")]
    public nint BlockFilesAllocator;

    /// <summary>Head of the map from map block to its event files.</summary>
    [FieldOffset(0x4D8)]
    [Source("CDEB70, called when a WorldBlockRes loads, adds the event files of the block; CDED10 frees them")]
    public nint BlockFilesHead;

    [FieldOffset(0x4E0)]
    [Source("map size beside its head")]
    public long BlockFilesCount;

    [FieldOffset(0x4E8)]
    [Source("map allocator")]
    public nint LodBlockFilesAllocator;

    /// <summary>Head of the map from a larger open world block to its event files.</summary>
    [FieldOffset(0x4F0)]
    [Source("CDF0A0, called when a WorldLodBlockRes loads, adds its event files; CDF330 frees them")]
    public nint LodBlockFilesHead;

    [FieldOffset(0x4F8)]
    [Source("map size beside its head")]
    public long LodBlockFilesCount;
}
