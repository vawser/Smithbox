using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEmkResManImp</summary>
[GameClass("CS::CSEmkResManImp", Vtable = 0x3AE64A8, Size = 0x4F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4F0)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>File with the event instruction definitions (test data).</summary>
    [FieldOffset(0x490)]
    [Source("15326C0 requests testdata:/event/common.emedf")]
    public nint CommonEmedfFile;

    /// <summary>Debug names for common.emevd (test data).</summary>
    [FieldOffset(0x498)]
    [Source("15326C0 requests testdata:/event/common.emeld")]
    public nint CommonEmeldFile;

    /// <summary>Events that run in every map.</summary>
    [FieldOffset(0x4A0)]
    [Source("15326C0 requests event:/common.emevd")]
    public nint CommonEmevdFile;

    /// <summary>Debug names for common_func.emevd (test data).</summary>
    [FieldOffset(0x4A8)]
    [Source("15326C0 requests testdata:/event/common_func.emeld")]
    public nint CommonFuncEmeldFile;

    /// <summary>Event templates that the maps share.</summary>
    [FieldOffset(0x4B0)]
    [Source("15326C0 requests event:/common_func.emevd")]
    public nint CommonFuncEmevdFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1533320.</summary>
    [FieldOffset(0x4B8)]
    public ulong Unk_4B8;

    /// <summary>Head of the map from map area to its event files.</summary>
    [FieldOffset(0x4C0)]
    [Source("1531AD0 requests event:/%s.emevd and its .emeld for a map area and adds both under the area's ID")]
    public nint AreaFilesHead;

    [FieldOffset(0x4D0)]
    [Source("map allocator; 1532010 adds to the map")]
    public nint BlockFilesAllocator;

    /// <summary>Head of the map from map block to its event files.</summary>
    [FieldOffset(0x4D8)]
    [Source("1532010 requests the event file of a map block and 1532240 looks it up")]
    public nint BlockFilesHead;
}
