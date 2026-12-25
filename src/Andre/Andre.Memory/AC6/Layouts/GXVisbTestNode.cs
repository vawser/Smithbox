using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXVisbTestNode</summary>
[GameClass("GXSG::GXVisbTestNode", Vtable = 0x3FA4F28, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GXVisbTestNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor 25E5B40 stores its argument")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("constructor 25E5B40 stores its argument; 25E61B0 gives the query back to it with 23B5B60")]
    public GXVisbTestSystem* VisibilityTestSystem;

    /// <summary>The tester whose tree this node is part of.</summary>
    [FieldOffset(0x20)]
    [Source("2388230 passes the tester to 25E5CE0, which stores it")]
    public GXVisbTester* Tester;

    [FieldOffset(0x28)]
    [Source("constructor 25E5B40 starts the list with it")]
    public nint ChildrenAllocator;

    /// <summary>List of the nodes below this one, as pointers.</summary>
    [FieldOffset(0x30)]
    [Source("25E67D0 calls virtual 2 of every entry")]
    public nint ChildrenBegin;

    [FieldOffset(0x38)]
    [Source("25E67D0 stops there")]
    public nint ChildrenEnd;

    [FieldOffset(0x40)]
    [Source("constructor 25E5B40")]
    public nint ChildrenCapacityEnd;

    /// <summary>Frames in a row in which none of the nodes below was visible.</summary>
    [FieldOffset(0x48)]
    [Source("25E7780 adds 1 while no child is visible, and at a limit tests this node instead of its children and sets it to 0")]
    public int ChildrenHiddenFrames;

    /// <summary>The node counts as visible up to this frame of the tester.</summary>
    [FieldOffset(0x4C)]
    [Source("25E67D0 raises it to FrameCount of the tester plus a few frames; 25E7780 counts a child as visible until then")]
    public int VisibleUntilFrame;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Frames the node has waited for the result of its test.</summary>
    [FieldOffset(0x54)]
    [Source("25E7520 adds 1 while the result of the query is not there and gives up above a limit; 0 once it is")]
    public sbyte QueryWaitFrames;

    /// <summary>Middle of the node.</summary>
    [FieldOffset(0x60)]
    [Source("25E5CE0 takes the middle of BoundsMin and BoundsMax")]
    public Vector4 Center;

    /// <summary>Half the size of the tested box.</summary>
    [FieldOffset(0x70)]
    [Source("25E5CE0 adds the tester's NodeBoundsMargin to the size of the bounds, halves it and multiplies it by NodeBoundsScale")]
    public Vector4 HalfExtents;

    /// <summary>Test on the graphics card that counts the visible pixels of the box.</summary>
    [FieldOffset(0x80)]
    [Source("25E7450 asks it for its state with 256FDD0; 25E61B0 gives it back to the test system")]
    public nint Query;

    /// <summary>0 outside the view, 1 hidden, 2 below a hidden node, 3 visible, 4 tested in place of its children, 5 first test running, 6 below a node not known yet, 7 not known yet.</summary>
    [FieldOffset(0x88)]
    [Source("25E6E70 sets 0 outside the view; 25E7600 sets 1 when the test saw almost nothing of the box, and 2 for the nodes below; 25E7450 sets 3 when it saw enough; 25E7780 sets 4 or 7 for a node tested in place of its children; 25E6660 sets 5 when it starts the first test; 25E7260 sets 7, and 6 for the nodes below")]
    public int State;

    /// <summary>0 outside the view, 1 partly in it, 2 fully in it.</summary>
    [FieldOffset(0x8C)]
    [Source("25E67D0 stores what the box test of the view volume gives")]
    public int ViewResult;

    /// <summary>Smallest corner of the node.</summary>
    [FieldOffset(0x90)]
    [Source("25E5CE0 copies it; constructor starts with an empty box")]
    public Vector4 BoundsMin;

    /// <summary>Largest corner of the node.</summary>
    [FieldOffset(0xA0)]
    [Source("25E5CE0 copies it")]
    public Vector4 BoundsMax;

    /// <summary>Radius of the sphere around the node.</summary>
    [FieldOffset(0xB0)]
    [Source("25E5CE0 takes the length of half the size of the bounds")]
    public float Radius;

    [FieldOffset(0xB4)]
    [Source("25E5CE0 takes the Y part of BoundsMax minus BoundsMin; 25E67D0 checks nodes lower than 8 apart")]
    public float Height;

    /// <summary>The node above this one.</summary>
    [FieldOffset(0xB8)]
    [Source("25E5CE0 stores its argument, none for the root; 25E67D0 starts with the parent's state")]
    public GXVisbTestNode* Parent;
}
