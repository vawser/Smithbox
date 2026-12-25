using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkResManImp. Loads and keeps the event scripts.</summary>
[GameClass("CS::CSEmkResManImp", Vtable = 0x2CA6760, Size = 0x500)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x500)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>File with the event instruction definitions (test data).</summary>
    [FieldOffset(0x490)]
    [Source("E26BE0 requests testdata:/event/common.emedf")]
    public nint CommonEmedfFile;

    /// <summary>Debug names for common.emevd (test data).</summary>
    [FieldOffset(0x498)]
    [Source("E26BE0 requests testdata:/event/common.emeld")]
    public nint CommonEmeldFile;

    /// <summary>Events that run in every map.</summary>
    [FieldOffset(0x4A0)]
    [Source("E26BE0 requests event:/common.emevd")]
    public nint CommonEmevdFile;

    /// <summary>Debug names for common_func.emevd (test data).</summary>
    [FieldOffset(0x4A8)]
    [Source("E26BE0 requests testdata:/event/common_func.emeld")]
    public nint CommonFuncEmeldFile;

    /// <summary>Event templates that the maps share.</summary>
    [FieldOffset(0x4B0)]
    [Source("E26BE0 requests event:/common_func.emevd")]
    public nint CommonFuncEmevdFile;

    [FieldOffset(0x4B8)]
    [Source("first member of the tree at 4C0")]
    public nint AreaScriptsAllocator;

    /// <summary>Map from an area number to its event script.</summary>
    [FieldOffset(0x4C0)]
    [Source("E25500 looks a number up to 99 up in it and tells the area loader 623E80 whether the script is loaded")]
    public nint AreaScripts;

    [FieldOffset(0x4C8)]
    [Source("element count of the tree at AreaScripts, set to 0 by constructor E24E00")]
    public ulong AreaScriptCount;

    [FieldOffset(0x4D0)]
    [Source("first member of the tree at 4D8")]
    public nint BlockScriptsAllocator;

    /// <summary>Map from a packed map ID to the event script of that map block.</summary>
    [FieldOffset(0x4D8)]
    [Source("E25C20 looks a map ID up in it for WorldBlockRes 67A070")]
    public nint BlockScripts;

    [FieldOffset(0x4E0)]
    [Source("element count of the tree at BlockScripts, set to 0 by constructor E24E00")]
    public ulong BlockScriptCount;

    [FieldOffset(0x4E8)]
    [Source("first member of the tree at 4F0")]
    public nint LodScriptsAllocator;

    /// <summary>Map from a packed map ID to the event script of that distant map block.</summary>
    [FieldOffset(0x4F0)]
    [Source("E262D0 looks a map ID up in it for WorldLodBlockRes 64FB50")]
    public nint LodScripts;

    [FieldOffset(0x4F8)]
    [Source("element count of the tree at LodScripts, set to 0 by constructor E24E00")]
    public ulong LodScriptCount;
}
