using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiSection. One navmesh of a map block as the AI world sees it.</summary>
[GameClass("CS::CSHkAiSection", Vtable = 0x3AA95F0, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSHkAiSection
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Place and rotation of the navmesh in the world, a 3x4 matrix.</summary>
    [FieldOffset(0x10)]
    [Source("5AA51F3 copies it from the navmesh of the map")]
    public fixed float WorldTransform[12];

    /// <summary>Not named yet. Seen: returned by 13E3340 virtual CS::CSHkAiSection[20].</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    /// <summary>Number of the section in the AI world.</summary>
    [FieldOffset(0x98)]
    [Source("constructor 13E2FB0 stores its argument; 13DF2B0 and 13E15C0 hand it to Havok as the section")]
    public uint SectionId;

    /// <summary>The navmesh that characters walk on.</summary>
    [FieldOffset(0xA0)]
    [Source("13E3BE0 makes it; 13E15C0 creates the hkaiNavMeshInstance in it")]
    public nint NaviMesh;

    /// <summary>Coarse graph of the navmesh, used to search long paths.</summary>
    [FieldOffset(0xA8)]
    [Source("13E3B70 makes it")]
    public CSHkAiGraph* Graph;

    /// <summary>Extra links of the navmesh, such as jumps and drops.</summary>
    [FieldOffset(0xB0)]
    [Source("13E3C60 makes it; 13E4680 creates a CSHkAiUserEdgePairInfo in it")]
    public nint UserEdges;

    /// <summary>Navmesh of the map that this section was made from.</summary>
    [FieldOffset(0xB8)]
    [Source("13E3790 stores the navmesh entry of the map that 1429270 loads")]
    public nint MapNavimesh;
}
