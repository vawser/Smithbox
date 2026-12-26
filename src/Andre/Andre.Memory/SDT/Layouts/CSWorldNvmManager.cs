using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldNvmManagerImp. The navmeshes of the loaded maps, with the game's own test of path finding.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp", Size = 0x2000)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2000)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x1C80)]
    [Source("constructor 1036AE0 stores its argument")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of legacy map areas, at most 20.</summary>
    [FieldOffset(0x1C88)]
    [Source("constructor 1036AE0 makes that many entries for Areas")]
    public int AreaCount;

    /// <summary>One entry for each legacy map area, 32 bytes each.</summary>
    [FieldOffset(0x1C90)]
    [Source("constructor 1036AE0 fills entries of 0x20 bytes with 102D040")]
    public nint Areas;

    /// <summary>Number of map blocks, at most 32.</summary>
    [FieldOffset(0x1C98)]
    [Source("constructor 1036AE0 makes that many entries for Blocks")]
    public int BlockCount;

    /// <summary>One entry for each map block, 208 bytes each.</summary>
    [FieldOffset(0x1CA0)]
    [Source("constructor 1036AE0 fills entries of 0xD0 bytes with 102E290")]
    public nint Blocks;

    /// <summary>Memory for up to 1024 loaded navmesh parts.</summary>
    [FieldOffset(0x1CA8)]
    [Source("103DFC0 allocates 1024 entries of 0x170 bytes, 103DD40 takes a free one")]
    public nint NavimeshPool;

    /// <summary>Moves AI characters through doors and other actions on objects.</summary>
    [FieldOffset(0x1CB0)]
    [Source("constructor 1036AE0")]
    public SprjObjActCtrl* ObjActCtrl;

    [FieldOffset(0x1CB8)]
    [Source("constructor 1036AE0 makes it and FDB270 registers it with the Havok AI world")]
    public SprjNvmPhysicsListener* PhysicsListener;

    /// <summary>Task that looks for the navmesh parts around a place.</summary>
    [FieldOffset(0x1CC0)]
    [Source("constructor 1036AE0; 103B4C0 waits for it")]
    public CSCollectNearNaviMeshParts* CollectNearParts;

    /// <summary>Entry of NavimeshPool that was taken last, 0 to 1023.</summary>
    [FieldOffset(0x1CC8)]
    [Source("103DD40 looks for a free entry of NavimeshPool from the one after it")]
    public int LastPoolIndex;

    /// <summary>Map area that the debug menu turns on and off.</summary>
    [FieldOffset(0x1CD0)]
    [Source("debug menu text Target World Area Idx")]
    public int TestAreaIndex;

    /// <summary>Map block that the debug menu turns on and off.</summary>
    [FieldOffset(0x1CD4)]
    [Source("debug menu text Target World Block Idx")]
    public int TestBlockIndex;

    /// <summary>Finds the path from TestPathStart to TestPathGoal. Null until the debug menu is used.</summary>
    [FieldOffset(0x1CD8)]
    [Source("debug menu 1038F50 makes it, 103CD30 searches a path with it")]
    public SprjRouteNavigator* TestRouteNavigator;

    [FieldOffset(0x1CE0)]
    [Source("vtable of an embedded NS_SPRJ::SprjWorldNvmManagerImp::CSRouteNavigatorInterfaceImpl, whose own fields aren't traced")]
    public nint TestNavigatorInterface;

    /// <summary>The navmesh face the player stands on. Null until the debug menu is used.</summary>
    [FieldOffset(0x1CE8)]
    [Source("debug menu 1038F50 makes it, 103E3E0 updates it with the player's position")]
    public StandingNavimeshFace* StandingFace;

    /// <summary>Debug tool that tests lists of paths from a file. Null until the debug menu is used.</summary>
    [FieldOffset(0x1CF0)]
    [Source("debug menu 1038F50 makes it with 101DD30, whose menus are named CSDbgNaviChecker and CSDbgNaviTestFileEdit")]
    public nint NaviChecker;

    [FieldOffset(0x1D00)]
    [Source("103CD30 hands it to the search of TestRouteNavigator as its start")]
    public Vector4 TestPathStart;

    [FieldOffset(0x1D10)]
    [Source("103CD30 hands it to the search of TestRouteNavigator as its goal")]
    public Vector4 TestPathGoal;

    /// <summary>Where the straight walk from TestPathStart ended.</summary>
    [FieldOffset(0x1D20)]
    [Source("103CD30 stores the end that the direct path test FD9F20 returns")]
    public Vector4 TestDirectPathEnd;

    /// <summary>Radius of the character that the test path is for, in metres.</summary>
    [FieldOffset(0x1D30)]
    [Source("103CD30 passes it to the searches; 0.5 at first")]
    public float TestPathRadius;

    /// <summary>Seconds the last test search took.</summary>
    [FieldOffset(0x1D34)]
    [Source("103CD30 stores the time around the search, 103CA10 shows it")]
    public float TestSearchTime;

    /// <summary>0 nothing tested, 1 path searched, 2 free line of sight, 3 straight walk.</summary>
    [FieldOffset(0x1D38)]
    [Source("103CD30 stores it, 103CA10 picks the text by it")]
    public int TestResult;

    /// <summary>Distance in metres for the near navmesh parts of the debug drawing.</summary>
    [FieldOffset(0x1D3C)]
    [Source("103A350 collects the parts within it, 103E3E0 also uses it as the drawing distance; 25 at first")]
    public float NearPartsDistance;

    [FieldOffset(0x1D40)]
    [Source("set allocator, 103A350")]
    public nint NearPartsAllocator;

    /// <summary>Head of the set of navmesh parts near the player, for the debug drawing.</summary>
    [FieldOffset(0x1D48)]
    [Source("103A350 fills it while DrawsLoadingNavimeshes is on")]
    public nint NearPartsHead;

    [FieldOffset(0x1D50)]
    [Source("set size beside its head")]
    public long NearPartCount;

    /// <summary>Height of the drawn edge numbers above the navmesh.</summary>
    [FieldOffset(0x1D58)]
    [Source("103E3E0 adds it to the height of the edge numbers; 0.05")]
    public float EdgeIndexHeight;

    /// <summary>Height of the drawn numbers of opposite edges and faces above the navmesh.</summary>
    [FieldOffset(0x1D5C)]
    [Source("103E3E0 adds it to the height of the opposite numbers; 0.1")]
    public float OppositeIndexHeight;

    [FieldOffset(0x1D60)]
    [Source("103E3E0 draws every loaded part when it is set")]
    public bool DrawsAllNavimeshes;

    /// <summary>Draw the navmesh part the player stands on.</summary>
    [FieldOffset(0x1D61)]
    [Source("103E3E0 draws the part of StandingFace")]
    public bool DrawsStandingNavimesh;

    [FieldOffset(0x1D62)]
    [Source("103E3E0 draws the parts within NearPartsDistance")]
    public bool DrawsNearNavimeshes;

    /// <summary>Draw the parts that are chosen for loading around the player.</summary>
    [FieldOffset(0x1D63)]
    [Source("103A350 fills the near parts only while it is set and 103E3E0 draws them")]
    public bool DrawsLoadingNavimeshes;

    [FieldOffset(0x1D64)]
    [Source("103E3E0")]
    public bool DrawsFaceIndices;

    [FieldOffset(0x1D65)]
    [Source("103E3E0")]
    public bool DrawsEdgeIndices;

    [FieldOffset(0x1D66)]
    [Source("103E3E0")]
    public bool DrawsOppositeFaceIndices;

    [FieldOffset(0x1D67)]
    [Source("103E3E0")]
    public bool DrawsOppositeEdgeIndices;

    [FieldOffset(0x1D68)]
    [Source("103E3E0")]
    public bool DrawsVertices;

    /// <summary>Draw the marks at the start and the goal of a path as tall lines.</summary>
    [FieldOffset(0x1D69)]
    [Source("5BCD70 makes the marks 5 instead of 0.1 metres high while it is set; the debug step 1023260 sets it")]
    public bool DrawsTallPathEnds;

    /// <summary>Write the distance to each drawn part.</summary>
    [FieldOffset(0x1D6A)]
    [Source("103E3E0")]
    public bool DrawsPartDistances;

    [FieldOffset(0x1D6B)]
    [Source("103E3E0; on at first")]
    public bool DrawsFaces;

    /// <summary>Which volumes for vertical casts are drawn: 0 none, 1 the valid ones, 2 all.</summary>
    [FieldOffset(0x1D7C)]
    [Source("103E3E0 compares it")]
    public int VerticalCastDrawMode;

    /// <summary>Navmesh attributes whose faces are drawn. Faces without an attribute are drawn only while every bit is on.</summary>
    [FieldOffset(0x1D80)]
    [Source("103E3E0 tests the attributes of each face with it; all bits on at first")]
    public uint FaceDrawMask;

    /// <summary>Bit of FaceDrawMask that the menu changes, 0 to 31.</summary>
    [FieldOffset(0x1D84)]
    [Source("debug menu 1038F50, 103CD30 changes that bit of FaceDrawMask")]
    public int SelectedMaskBit;

    /// <summary>Navmesh attribute that the menu sets on test faces.</summary>
    [FieldOffset(0x1D88)]
    [Source("103CD30 passes it to 1037C60 as the flag number")]
    public byte TestFlag;

    /// <summary>Entity ID of the group of navmesh faces whose attribute the menu changes.</summary>
    [FieldOffset(0x1D8C)]
    [Source("103CD30 passes it to 1037C60")]
    public int TestNodeBankEntityId;

    /// <summary>What the menu does with TestFlag: 0 set, 1 clear.</summary>
    [FieldOffset(0x1D90)]
    [Source("103CD30 passes it to 1037C60")]
    public byte TestFlagOperation;

    /// <summary>Debug tool that makes collision for characters from the navmesh.</summary>
    [FieldOffset(0x1D98)]
    [Source("constructor 1036A50; its menu callbacks 103C340 and 103C8E0 are named ChrHitCreator")]
    public ChrHitCreator ChrHitCreator;

    /// <summary>Camera that stands in for the player in the debug drawing.</summary>
    [FieldOffset(0x1DD0)]
    [Source("103B2F0 stores its argument, 103D9C0 takes the position from it when there is no player")]
    public nint DrawCamera;

    /// <summary>First of the faces that NearFaceCount counts.</summary>
    [FieldOffset(0x1DD8)]
    [Source("103CD30 adds up to 64 entries of 8 bytes with 103F870, 103E3E0 draws them")]
    public NavimeshFaceId FirstNearFace;

    /// <summary>Navmesh faces that the debug menu collected around the player, at most 64.</summary>
    [FieldOffset(0x1FE0)]
    [Source("103CD30 collects up to 64 faces around the player for its menu line Collect Near Faces, 103E3E0 draws this many")]
    public long NearFaceCount;

    /// <summary>Function that chooses the color of a drawn face; 0 for the built-in one. Only the constructor writes it, with 0.</summary>
    [FieldOffset(0x1FE8)]
    [Source("103E3E0 draws the faces with it instead of 103DA60, which works out a color from the attributes of a face")]
    public nint FaceColorFunction;

    [FieldOffset(0x1FF0)]
    public ulong Unk_1FF0;
}
