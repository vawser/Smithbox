using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::StageRend points to at 0x828. It has no vtable, so the game doesn't tell its name. Map blocks with lights that depend on regions.</summary>
[GameClass("CS::StageRend+828")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x23D)]
public unsafe struct CSRegionLightManager
{
    [FieldOffset(0x0)]
    [Source("first member of the search tree at 8 (function 12D7C00)")]
    public nint BlocksAllocator;

    /// <summary>Map blocks that have region lights, by map id.</summary>
    [FieldOffset(0x8)]
    [Source("function 12D7D30 looks for the map id and adds an entry when there is none; C5C980 calls it for every map block that has region lights")]
    public nint Blocks;

    [FieldOffset(0x10)]
    [Source("function AB86E0, which adds to search trees of this kind, counts it up")]
    public long BlockCount;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1A0)]
    public byte Unk_1A0;

    /// <summary>Not named yet. Seen: compared with CSRegionLightManager&lt;CS::StageRend+828&gt;+1F0; points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: compared with a calculation with CSRegionLightManager&lt;CS::StageRend+828&gt;+1E8; compared with CSRegionLightManager&lt;CS::StageRend+828&gt;+1E8; sub CSRegionLightManager&lt;CS::StageRend+828&gt;+1E8.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: inc; set to 0; set to 4E20h.</summary>
    [FieldOffset(0x238)]
    public uint Unk_238;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x23C)]
    public byte Unk_23C;
}
