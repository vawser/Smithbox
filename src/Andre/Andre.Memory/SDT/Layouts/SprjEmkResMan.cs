using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkResManImp. Keeps the event files (EMEVD) of the loaded maps.</summary>
[GameClass("NS_SPRJ::SprjEmkResManImp", Vtable = 0x2B8F200, Size = 0x800)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x800)]
public unsafe struct SprjEmkResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Areas and blocks of the world, to number the files by.</summary>
    [FieldOffset(0x488)]
    [Source("108A3B0 asserts m_pWorldRes")]
    public WorldInfoOwner* WorldInfoOwner;

    /// <summary>File with the event instruction definitions, for debugging.</summary>
    [FieldOffset(0x490)]
    [Source("108A780 requests event:/common.emedf")]
    public nint CommonEmedfFile;

    /// <summary>Debug names for common.emevd.</summary>
    [FieldOffset(0x498)]
    [Source("108A780 requests event:/common.emeld")]
    public nint CommonEmeldFile;

    /// <summary>Events that run in every map.</summary>
    [FieldOffset(0x4A0)]
    [Source("108A780 requests event:/common.emevd")]
    public nint CommonEmevdFile;

    /// <summary>Debug names for common_func.emevd.</summary>
    [FieldOffset(0x4A8)]
    [Source("108A780 requests event:/common_func.emeld")]
    public nint CommonFuncEmeldFile;

    /// <summary>Events that map scripts start with their own arguments.</summary>
    [FieldOffset(0x4B0)]
    [Source("108A780 requests event:/common_func.emevd")]
    public nint CommonFuncEmevdFile;

    /// <summary>Event files of the map areas, two for each of up to 20 areas: emeld, then emevd.</summary>
    [FieldOffset(0x4B8)]
    [Source("1089830 requests event:/%s.emeld and event:/%s.emevd for an area, 1089B10 frees them")]
    public fixed long AreaFiles[40];

    /// <summary>Event files of the map blocks, two for each of up to 32 blocks.</summary>
    [FieldOffset(0x5F8)]
    [Source("108A3B0 frees two files at the entry of a block")]
    public fixed long BlockFiles[64];

    /// <summary>Page in the debug menu.</summary>
    [FieldOffset(0x7F8)]
    [Source("108AC50 makes it, 108ABD0 removes it")]
    public nint DebugMenu;
}
