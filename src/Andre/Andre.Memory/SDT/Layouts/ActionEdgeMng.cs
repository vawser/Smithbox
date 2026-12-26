using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ActionEdgeMngImp. Its size isn't known: the struct ends at the last field found. Finds the edges a character can hang on, press against or reach with the grappling hook</summary>
[GameClass("NS_SPRJ::ActionEdgeMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct ActionEdgeMng
{
    /// <summary>Allocator of MapEdges.</summary>
    [FieldOffset(0x0)]
    [Source("EF3D20 frees MapEdges with it")]
    public nint MapEdgesAllocator;

    /// <summary>Array of pointers to the edges of the loaded maps.</summary>
    [FieldOffset(0x8)]
    [Source("EF4300 adds the edges of a map (EEF250) and EF7440 looks for the map; EF4830 finds an edge by its ID here")]
    public nint MapEdges;

    /// <summary>End of the used part of MapEdges.</summary>
    [FieldOffset(0x10)]
    [Source("EF4830 stops there")]
    public nint MapEdgesEnd;

    /// <summary>End of the memory of MapEdges.</summary>
    [FieldOffset(0x18)]
    [Source("EF7580 makes the array larger by it")]
    public nint MapEdgesCapacity;

    /// <summary>Edges that hang on the dummy points of a character.</summary>
    [FieldOffset(0x20)]
    [Source("vtable of an embedded NS_SPRJ::ActionEdgeMngImp+20, whose own fields aren't traced")]
    public nint AttachedEdges;

    /// <summary>Not named yet. Seen: compared with ActionEdgeMng&lt;NS_SPRJ::ActionEdgeMngImp&gt;+38; is an index into a table; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with ActionEdgeMng&lt;NS_SPRJ::ActionEdgeMngImp&gt;+30; compared with a calculation with ActionEdgeMng&lt;NS_SPRJ::ActionEdgeMngImp&gt;+30; sub ActionEdgeMng&lt;NS_SPRJ::ActionEdgeMngImp&gt;+30.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Edges made with a debug editor inside the game or loaded from its XML files. Empty unless that setting is on; it is off by default.</summary>
    [FieldOffset(0x48)]
    [Source("vtable of an embedded NS_SPRJ::ActionEdgeMngImp+20, whose own fields aren't traced")]
    public nint TempEdges;

    /// <summary>Pairs of edge IDs that the character may move between, up to 10; -1 for none.</summary>
    [FieldOffset(0x70)]
    [Source("an event instruction (909190) adds and removes pairs with EF4DF0; EF4B00 asks whether two edges are a pair")]
    public fixed ulong LinkedEdgePairs[20];

    [FieldOffset(0x110)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    /// <summary>Debug menu of the edges; null for none.</summary>
    [FieldOffset(0x138)]
    [Source("EF6CE0 creates the menu \"エッジデバッグ描画\" and stores it, EF6C60 removes it")]
    public nint DebugMenu;

    /// <summary>
    /// Bit 0: DebugDrawEdges. Debug: draws the edges (debug menu EF57C0; C287D0 switches it)<br/>
    /// Bit 1: DebugDrawEdgeNames. Debug: writes the name of each edge (debug menu EF57C0)<br/>
    /// Bit 2: DebugDrawNameSource. Debug: adds what the edge was made from to its name (debug menu EF57C0, adds the origin to the edge name)<br/>
    /// Bit 3: DebugDrawGroupId (debug menu EF57C0)<br/>
    /// Bit 4: DebugDrawVariationId (debug menu EF57C0)<br/>
    /// Bit 5: DebugDrawLineIndex (debug menu EF57C0)<br/>
    /// Bit 6: DebugDrawEdgeIndex (debug menu EF57C0)<br/>
    /// Bit 7: DebugDrawDirections. Debug: draws which way the edges face (debug menu EF57C0)<br/>
    /// </summary>
    [FieldOffset(0x140)]
    public byte Flags_140;
    public readonly bool DebugDrawEdges => (Flags_140 >> 0 & 1) != 0;
    public readonly bool DebugDrawEdgeNames => (Flags_140 >> 1 & 1) != 0;
    public readonly bool DebugDrawNameSource => (Flags_140 >> 2 & 1) != 0;
    public readonly bool DebugDrawGroupId => (Flags_140 >> 3 & 1) != 0;
    public readonly bool DebugDrawVariationId => (Flags_140 >> 4 & 1) != 0;
    public readonly bool DebugDrawLineIndex => (Flags_140 >> 5 & 1) != 0;
    public readonly bool DebugDrawEdgeIndex => (Flags_140 >> 6 & 1) != 0;
    public readonly bool DebugDrawDirections => (Flags_140 >> 7 & 1) != 0;

    /// <summary>Bit 0: DebugDrawLandingPoints (debug menu EF57C0)</summary>
    [FieldOffset(0x141)]
    public byte Flags_141;
    public readonly bool DebugDrawLandingPoints => (Flags_141 >> 0 & 1) != 0;

    /// <summary>Debug: only edges of this type are drawn.</summary>
    [FieldOffset(0x144)]
    [Source("debug menu EF57C0, type of the drawn edges")]
    public int DebugDrawEdgeType;

    /// <summary>Debug: only this group is drawn; -1 for all.</summary>
    [FieldOffset(0x148)]
    [Source("debug menu EF57C0, group ID of the drawn edges")]
    public int DebugDrawGroup;

    /// <summary>Debug: only this variation is drawn; -1 for all.</summary>
    [FieldOffset(0x14C)]
    [Source("debug menu EF57C0, variation of the drawn edges")]
    public int DebugDrawVariation;

    /// <summary>Debug: only edges of this origin are drawn.</summary>
    [FieldOffset(0x150)]
    [Source("debug menu EF57C0, what the drawn edges were made from")]
    public int DebugDrawEdgeSource;

    /// <summary>Debug: only edges in this state are drawn.</summary>
    [FieldOffset(0x154)]
    [Source("debug menu EF57C0, state of the drawn edges")]
    public byte DebugDrawEdgeState;

    /// <summary>Debug: thickness of the drawn edges in metres.</summary>
    [FieldOffset(0x158)]
    [Source("debug menu EF6CE0")]
    public float DebugLineThickness;

    /// <summary>Debug: size of the drawn corners in metres.</summary>
    [FieldOffset(0x15C)]
    [Source("debug menu EF6CE0")]
    public float DebugVertexSize;

    /// <summary>Debug: distance up to which edges are drawn, in metres.</summary>
    [FieldOffset(0x160)]
    [Source("debug menu EF6CE0")]
    public float DebugDrawDistance;

    /// <summary>Allocator of DebugPickedEdges.</summary>
    [FieldOffset(0x168)]
    [Source("EF3D20 frees DebugPickedEdges with it")]
    public nint DebugPickedEdgesAllocator;

    /// <summary>Debug: IDs of the edges picked in the menu.</summary>
    [FieldOffset(0x170)]
    [Source("EED0B0, the menu of one edge, adds (EED990) and removes (EEC510) its ID")]
    public nint DebugPickedEdges;

    /// <summary>End of the used part of DebugPickedEdges.</summary>
    [FieldOffset(0x178)]
    [Source("EEC510 lowers it by one entry")]
    public nint DebugPickedEdgesEnd;

    /// <summary>End of the memory of DebugPickedEdges.</summary>
    [FieldOffset(0x180)]
    [Source("EF3D20 clears it with the rest")]
    public nint DebugPickedEdgesCapacity;

    /// <summary>Debug: edge that was selected last.</summary>
    [FieldOffset(0x188)]
    [Source("EECE60, an action in the menu of an edge, stores the ID of the edge")]
    public ulong DebugSelectedEdgeId;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to EEAD30.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;
}
