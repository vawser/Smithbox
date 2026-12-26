using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXVisbTestNode. Box in the tree of the visibility test. While it is hidden behind other things, nothing inside it is drawn.</summary>
[GameClass("GXSG::GXVisbTestNode", Vtable = 0x3263AB8, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GXVisbTestNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor 386600 stores its argument; 386760 makes child nodes with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("constructor 386600 stores its argument; queries go back to its pool (386CE0)")]
    public GXVisbTestSystem* TestSystem;

    /// <summary>Tester the tree belongs to.</summary>
    [FieldOffset(0x20)]
    [Source("3866A0 stores its argument; 386910 compares its TestedFrameCount with VisibleUntilFrame")]
    public GXVisbTester* Tester;

    [FieldOffset(0x28)]
    [Source("constructor 386600 stores the allocator as the head of the vector at +30")]
    public nint ChildrenAllocator;

    /// <summary>Nodes for the smaller boxes inside this one.</summary>
    [FieldOffset(0x30)]
    [Source("386760 adds a child; 386C00 goes on with each of them; 3879B0 deletes them")]
    public nint ChildrenBegin;

    [FieldOffset(0x38)]
    [Source("end of the vector at +30 (386760)")]
    public nint ChildrenEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the vector at +30, cleared by 386600")]
    public nint ChildrenCapacityEnd;

    [FieldOffset(0x48)]
    [Source("386E00 raises it each frame while State is 3 and starts a new test after 10")]
    public int VisibleFrameCount;

    /// <summary>The node counts as visible until the tester reaches this frame.</summary>
    [FieldOffset(0x4C)]
    [Source("386910 sets it 5 or 6 past the tester's frame count; 382090 draws the node while it is above that count")]
    public int VisibleUntilFrame;

    /// <summary>Level in the tree; 0 at the top.</summary>
    [FieldOffset(0x50)]
    [Source("386760 gives a child the number of its parent plus 1")]
    public int Depth;

    [FieldOffset(0x54)]
    [Source("387030 raises it each frame in which the test of a hidden node has no result, and shows the node after more than 2")]
    public sbyte MissingResultCount;

    /// <summary>Middle of the box.</summary>
    [FieldOffset(0x60)]
    [Source("3876E0 works it out from the bounds")]
    public Vector3 Center;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss GXSG::GXVisbTestNode+6C).</summary>
    [FieldOffset(0x6C)]
    public float Unk_6C;

    /// <summary>Half size of the box that is tested.</summary>
    [FieldOffset(0x70)]
    [Source("3876E0 takes half the size of the bounds, grown by two settings of the tester; 387880 checks whether the camera is inside")]
    public Vector3 TestHalfSize;

    /// <summary>GPU query of the running test.</summary>
    [FieldOffset(0x80)]
    [Source("386EF0 reads its state (+20) and pixel count (+28); 386CE0 gives it back to the test system")]
    public nint Query;

    /// <summary>0: out of view, 1: hidden, 2: inside a hidden node, 3: visible, 4 and 5: being tested, 6 and 7: not tested yet.</summary>
    [FieldOffset(0x88)]
    [Source("387420 sets 0 when the box leaves the view; 386EF0 sets 1 for 10 pixels or less, else 3, and 2 on the children of a hidden node; 386E00 sets 4 for a new test; 382090 does not draw 1 and 2")]
    public int State;

    /// <summary>Where the box lies to the view: 0 outside, 1 on its edge, else inside.</summary>
    [FieldOffset(0x8C)]
    [Source("386910 stores the answer of the view check for the box; a child is only checked when its parent has 1")]
    public int ViewState;

    /// <summary>Lower corner of the box.</summary>
    [FieldOffset(0x90)]
    [Source("3866A0 copies the box it is given; 381DF0 updates it when the tree node grows")]
    public Vector4 BoundsMin;

    /// <summary>Upper corner of the box.</summary>
    [FieldOffset(0xA0)]
    [Source("3866A0 copies the box it is given; 381DF0 updates it when the tree node grows")]
    public Vector4 BoundsMax;

    /// <summary>Radius of the sphere around the box.</summary>
    [FieldOffset(0xB0)]
    [Source("3876E0 stores the length of half the box; 386910 checks the sphere against the view")]
    public float Radius;

    [FieldOffset(0xB4)]
    [Source("3866A0 stores the Y size of the box")]
    public float Height;

    /// <summary>Node of the bigger box; null at the top.</summary>
    [FieldOffset(0xB8)]
    [Source("3866A0 stores its argument; 386760 gives the node itself")]
    public GXVisbTestNode* Parent;
}
