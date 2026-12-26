using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXVisbTester</summary>
[GameClass("GXSG::GXVisbTester", Vtable = 0x3248B78, Size = 0x300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x300)]
public unsafe struct GXVisbTester
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXSgEntity GXSgEntity;

    [FieldOffset(0x80)]
    [Source("209FD0 and 20A070 make the root node and the items from it")]
    public nint Allocator;

    /// <summary>The system that made the tester.</summary>
    [FieldOffset(0x88)]
    [Source("constructor 2097C0 stores it; 209FD0 gives it to the root node and 3130F0 to every item")]
    public GXVisbTestSystem* VisibilityTestSystem;

    /// <summary>Top of the tree of nodes whose visibility is tested.</summary>
    [FieldOffset(0x90)]
    [Source("209FD0 makes it; 20A270 empties it, resets it or draws it")]
    public GXVisbTestNode* RootNode;

    [FieldOffset(0x98)]
    [Source("20A270 only resets the results and leaves when it is 0")]
    public bool IsEnabled;

    /// <summary>Things hidden behind others are looked for; otherwise only the view decides.</summary>
    [FieldOffset(0x99)]
    [Source("107AF20 copies it from the stage renderer each frame; 20A270 throws away the results of all nodes and items when it is 0, and then only works out what lies in the view, without starting a test")]
    public bool AreTestsMade;

    /// <summary>The single items are tested, not only the tree.</summary>
    [FieldOffset(0x9A)]
    [Source("20A270 goes through Items only when it is set, else all of them count as visible; starts at 1")]
    public bool AreItemsTested;

    /// <summary>Makes the tested boxes of the nodes larger.</summary>
    [FieldOffset(0x9C)]
    [Source("3876E0 multiplies half the size of a node by it; 209E00 sets 1")]
    public float NodeBoundsScale;

    /// <summary>Added to the size of the tested boxes of the nodes, in metres.</summary>
    [FieldOffset(0xA0)]
    [Source("3876E0 adds it to the size of a node; 209E00 sets 1")]
    public float NodeBoundsMargin;

    /// <summary>Nodes this close to the camera are not tested, in metres.</summary>
    [FieldOffset(0xB0)]
    [Source("387880 tests a sphere of this radius around the camera against the box of a node; 209E00 sets 15")]
    public float NodeNearDistance;

    /// <summary>Items this close to the camera always count as visible, in metres.</summary>
    [FieldOffset(0xB4)]
    [Source("20A270 uses it, or the item's own distance if that is larger, as the radius of a sphere around the camera; an item that touches it counts as visible; 209E00 sets 4")]
    public float ItemNearDistance;

    /// <summary>The test looks ahead to the direction the camera turns.</summary>
    [FieldOffset(0xF6)]
    [Source("20A270 works out which screen edges the camera turns to, from TurnAngles, only when it is set")]
    public bool PredictsTurning;

    [FieldOffset(0xF7)]
    [Source("20A270 works out MovedVertically only when it is set")]
    public bool ChecksVerticalMove;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: used in sub with GXSG::GXVisbTester+110; tested for 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: sub GXSG::GXVisbTester+100; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    [Source("209E00 grows the list Items with it")]
    public nint ItemsAllocator;

    /// <summary>List of the things whose visibility is tested, as pointers.</summary>
    [FieldOffset(0x120)]
    [Source("20A270 goes through every entry each frame, finds its state against the view and starts its test; 20A160 takes one out")]
    public nint ItemsBegin;

    [FieldOffset(0x128)]
    [Source("end of the same list")]
    public nint ItemsEnd;

    [FieldOffset(0x130)]
    [Source("209E00 compares it with ItemsBegin to see whether the list must grow")]
    public nint ItemsCapacityEnd;

    [FieldOffset(0x138)]
    [Source("first member of the list that 3131D0 adds an item to")]
    public nint DrawnItemsAllocator;

    /// <summary>List of the items whose boxes are drawn for the test this frame.</summary>
    [FieldOffset(0x140)]
    [Source("3131D0 adds an item that needs a test; 20AA90 draws them; 20A160 also takes an item out of it; 20A270 empties the list before the tests of a frame")]
    public nint DrawnItemsBegin;

    [FieldOffset(0x148)]
    [Source("end of the same list; 20A270 sets it back to the start")]
    public nint DrawnItemsEnd;

    [FieldOffset(0x150)]
    [Source("209E00 compares it with DrawnItemsBegin to see whether the list must grow")]
    public nint DrawnItemsCapacityEnd;

    /// <summary>All results were thrown away in this frame.</summary>
    [FieldOffset(0x15C)]
    [Source("20A270 clears it at the start and sets it when it throws away all results")]
    public bool IsReset;

    /// <summary>The camera moved straight up or down this frame.</summary>
    [FieldOffset(0x15F)]
    [Source("20A270 sets it when the camera moved less than 0.005 over the ground but more than 0.1 along its own up axis since the last frame")]
    public bool MovedVertically;

    /// <summary>Frames tested so far.</summary>
    [FieldOffset(0x160)]
    [Source("20A270 raises it in every frame in which tests are made; 386910 adds a number of frames to it for the frame until which a node stays visible")]
    public int FrameCount;

    /// <summary>Camera position of the last frame.</summary>
    [FieldOffset(0x164)]
    [Source("20A270 subtracts it from the new camera position and stores that at the end")]
    public Vector3 LastCameraPosition;

    /// <summary>Vertical field of view of the last frame, in radians.</summary>
    [FieldOffset(0x170)]
    [Source("20A270 stores the FieldOfView of the view volume in it at the end")]
    public float LastFieldOfView;

    /// <summary>Direction the camera looked in the last frame.</summary>
    [FieldOffset(0x180)]
    [Source("20A270 works out the turn from it to the third row of the new camera matrix and stores that row at the end")]
    public Vector4 LastCameraForward;

    [FieldOffset(0x2D0)]
    [Source("first member of the list that 387790 adds a node to")]
    public nint TestedNodesAllocator;

    /// <summary>List of the nodes whose boxes are drawn for the test this frame.</summary>
    [FieldOffset(0x2D8)]
    [Source("387790 adds a node that needs a test; 20AA90 draws them; 20A270 empties the list before the tests of a frame")]
    public nint TestedNodesBegin;

    [FieldOffset(0x2E0)]
    [Source("end of the same list; 20A270 sets it back to the start")]
    public nint TestedNodesEnd;

    [FieldOffset(0x2E8)]
    [Source("209E00 compares it with TestedNodesBegin to see whether the list must grow")]
    public nint TestedNodesCapacityEnd;

    /// <summary>How far the camera turned up or down and sideways since the last frame, in radians.</summary>
    [FieldOffset(0x2F0)]
    [Source("20A270 stores twice the arcsine of the turn along the camera's right axis, then along its up axis, and compares them with 0.01 and 0.03")]
    public fixed float TurnAngles[2];

    /// <summary>Debug window of the visibility test.</summary>
    [FieldOffset(0x2F8)]
    [Source("20B840 makes a dialog titled \"Occlusion Culling\" and stores it here")]
    public GUITweakerDialog* DebugDialog;
}
