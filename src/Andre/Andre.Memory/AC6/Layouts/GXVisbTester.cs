using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXVisbTester</summary>
[GameClass("GXSG::GXVisbTester", Vtable = 0x3E54288, Size = 0x360)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x360)]
public unsafe struct GXVisbTester
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXSgEntity GXSgEntity;

    [FieldOffset(0x90)]
    [Source("constructor 2387A40 stores its argument; 2388230 and 2389280 allocate from it")]
    public nint Allocator;

    /// <summary>The system that made the tester.</summary>
    [FieldOffset(0x98)]
    [Source("constructor 2387A40 stores its argument, the system at 80 of CSGraphicsImp; 2388230 gives it to the root node, 2388F80 to the drawing")]
    public GXVisbTestSystem* VisibilityTestSystem;

    /// <summary>Top of the tree of nodes whose visibility is tested.</summary>
    [FieldOffset(0xA0)]
    [Source("2388230 makes it with 25E5B40; 238A620 calls its virtual 2 each frame; freed by 2389560")]
    public GXVisbTestNode* RootNode;

    [FieldOffset(0xA8)]
    [Source("238A620 only resets the results and leaves when it is 0")]
    public bool IsEnabled;

    /// <summary>Things hidden behind others are looked for; otherwise only the view decides.</summary>
    [FieldOffset(0xA9)]
    [Source("238A620 throws away the results of all nodes and items when it is 0, and then only works out what lies in the view, without starting a test")]
    public bool AreTestsMade;

    [FieldOffset(0xAA)]
    [Source("238A620 goes through Items only when it is set, and resets them with 25E7DB0 otherwise")]
    public bool AreItemsTested;

    /// <summary>Makes the tested boxes of the nodes larger.</summary>
    [FieldOffset(0xAC)]
    [Source("25E5CE0 and 25E6660 multiply half the size of a node by it; 1")]
    public float NodeBoundsScale;

    /// <summary>Added to the size of the tested boxes of the nodes, in metres.</summary>
    [FieldOffset(0xB0)]
    [Source("25E5CE0 and 25E6660 add it to the size of a node; 1")]
    public float NodeBoundsMargin;

    /// <summary>Nodes this close to the camera always count as visible, in metres.</summary>
    [FieldOffset(0xC0)]
    [Source("25E6DD0 tests a sphere of this radius around the camera against the box of a node; such a node is drawn without a test; 15")]
    public float NodeNearDistance;

    /// <summary>Items this close to the camera always count as visible, in metres.</summary>
    [FieldOffset(0xC4)]
    [Source("25E7DF0 uses it as the radius of a sphere around the camera, or the item's own distance if that is larger; an item that touches it counts as visible; 4")]
    public float ItemNearDistance;

    /// <summary>From this distance on, low hidden nodes still count as visible for two frames.</summary>
    [FieldOffset(0xF8)]
    [Source("25E67D0 compares the distance along the view axis with it for nodes lower than 8 that lie fully in the view and were hidden by a test, and sets VisibleUntilFrame two frames ahead; only while the byte at 19E is set, and no function that sets it was found; 40")]
    public float SmallNodeDistance;

    /// <summary>The test looks ahead to the side the camera turns to.</summary>
    [FieldOffset(0x106)]
    [Source("238A620 works out which screen edges the camera turns to, from TurnAngles, only when it is set")]
    public bool PredictsTurning;

    [FieldOffset(0x107)]
    [Source("238A620 works out MovedVertically only when it is set")]
    public bool ChecksVerticalMove;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 238A150.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: used in sub with GXSG::GXVisbTester+120; tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: sub GXSG::GXVisbTester+110; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    [Source("2389280 grows the list Items with it")]
    public nint ItemsAllocator;

    /// <summary>List of the things whose visibility is tested, as pointers.</summary>
    [FieldOffset(0x130)]
    [Source("238A620 goes through every entry each frame, finds its state against the view and starts its test; 23885C0 takes one out")]
    public nint ItemsBegin;

    [FieldOffset(0x138)]
    [Source("end of the same list")]
    public nint ItemsEnd;

    [FieldOffset(0x140)]
    [Source("2389280 compares it with ItemsBegin to see whether the list must grow")]
    public nint ItemsCapacityEnd;

    [FieldOffset(0x148)]
    [Source("first member of the list that 23881E0 adds an item to")]
    public nint DrawnItemsAllocator;

    /// <summary>List of the items whose boxes are drawn for the test this frame.</summary>
    [FieldOffset(0x150)]
    [Source("25E8000 starts a test of an item and adds it with 23881E0; 238A620 empties the list before the tests of a frame; 23885C0 also takes an item out of it")]
    public nint DrawnItemsBegin;

    [FieldOffset(0x158)]
    [Source("end of the same list; 238A620 sets it back to the start")]
    public nint DrawnItemsEnd;

    [FieldOffset(0x160)]
    [Source("2389280 compares it with DrawnItemsBegin and makes room for 32")]
    public nint DrawnItemsCapacityEnd;

    /// <summary>Lock of the item lists.</summary>
    [FieldOffset(0x168)]
    [Source("23885C0, 23890A0 and 238A620 lock it while they go through Items")]
    public DLPlainLightMutex ItemsMutex;

    /// <summary>All results are already thrown away.</summary>
    [FieldOffset(0x19C)]
    [Source("23890A0 does nothing when it is set and sets it at the end; 238A620 clears it")]
    public bool IsReset;

    /// <summary>The camera moved straight up or down this frame.</summary>
    [FieldOffset(0x19F)]
    [Source("238A620 sets it when the camera moved less than 0.005 over the ground but more than 0.1 along its own up axis since the last frame")]
    public bool MovedVertically;

    /// <summary>Frames tested so far.</summary>
    [FieldOffset(0x1A0)]
    [Source("238A620 adds 1 each frame; 25E67D0 adds a number of frames to it for the frame until which a node stays visible")]
    public int FrameCount;

    /// <summary>Camera position of the last frame.</summary>
    [FieldOffset(0x1A4)]
    [Source("238A620 subtracts it from the new camera position and stores that at the end")]
    public Vector3 LastCameraPosition;

    /// <summary>Vertical field of view of the last frame, in radians.</summary>
    [FieldOffset(0x1B0)]
    [Source("238A620 stores the FieldOfView of the view volume in it at the end")]
    public float LastFieldOfView;

    /// <summary>Direction the camera looked in the last frame.</summary>
    [FieldOffset(0x1C0)]
    [Source("238A620 works out the turn from it to the third row of the new camera matrix and stores that row at the end")]
    public Vector4 LastCameraForward;

    [FieldOffset(0x310)]
    [Source("first member of the list that 2388200 adds a node to")]
    public nint TestedNodesAllocator;

    /// <summary>List of the nodes whose boxes are drawn for the test this frame; an entry can be empty.</summary>
    [FieldOffset(0x318)]
    [Source("2388200 adds a node that needs a test; 2388590 sets the entry of a node to 0; 238A620 empties the list each frame")]
    public nint TestedNodesBegin;

    [FieldOffset(0x320)]
    [Source("2388590 searches the list up to it; 238A620 sets it back to the start")]
    public nint TestedNodesEnd;

    [FieldOffset(0x328)]
    [Source("2389280 compares it with TestedNodesBegin and makes room for 100")]
    public nint TestedNodesCapacityEnd;

    /// <summary>How far the camera turned up or down and sideways since the last frame, in radians.</summary>
    [FieldOffset(0x330)]
    [Source("238A620 stores twice the arcsine of the turn along the camera's right axis, then along its up axis, and compares them with 0.01 and 0.03")]
    public fixed float TurnAngles[2];

    /// <summary>Not named yet. Seen: passed as rcx to 24AA740; add 10h; tested for 0.</summary>
    [FieldOffset(0x338)]
    public ulong Unk_338;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x350)]
    public ulong Unk_350;
}
