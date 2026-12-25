using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTester</summary>
[GameClass("GXSG::GXVisbTester", Vtable = 0x2F17D58, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct GXVisbTester
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXSgEntity GXSgEntity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: passed as r8 to 1A4A5C0; passed as r8 to 1AEDFA0; passed as rdx to 1A4A130.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Top of the tree of nodes whose visibility is tested.</summary>
    [FieldOffset(0xA0)]
    [Source("1A49550 resets it with 1BF3F00, a function of GXVisbTestNode; 1A495F0 calls its virtual 2 each frame; freed by 1A4A040")]
    public GXVisbTestNode* RootNode;

    [FieldOffset(0xA8)]
    [Source("1A495F0 only resets the results and leaves when it is 0")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA9)]
    public byte Unk_A9;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0xAA)]
    public byte Unk_AA;

    /// <summary>The test looks ahead to the side the camera turns to.</summary>
    [FieldOffset(0x106)]
    [Source("1A495F0 works out which screen edges the camera turns to, from TurnAngles, only when it is set")]
    public bool PredictsTurning;

    [FieldOffset(0x107)]
    [Source("1A495F0 works out MovedVertically only when it is set")]
    public bool ChecksVerticalMove;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: used in sub with GXSG::GXVisbTester+120; tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: sub GXSG::GXVisbTester+110; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    [Source("1A49D60 grows the list Items with it")]
    public nint ItemsAllocator;

    /// <summary>List of the things whose visibility is tested, as pointers.</summary>
    [FieldOffset(0x130)]
    [Source("1A495F0 goes through every entry each frame, finds its state against the view and starts its test; 1A48B70 takes one out")]
    public nint ItemsBegin;

    [FieldOffset(0x138)]
    [Source("end of the same list")]
    public nint ItemsEnd;

    [FieldOffset(0x140)]
    [Source("1A49D60 compares it with ItemsBegin to see whether the list must grow")]
    public nint ItemsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1A4A3E0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: copied to GXSG::GXVisbTester+158; used in sub with GXSG::GXVisbTester+160; tested for 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: sub GXSG::GXVisbTester+150; set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x17C)]
    public byte Unk_17C;

    /// <summary>The camera moved straight up or down this frame.</summary>
    [FieldOffset(0x17F)]
    [Source("1A495F0 sets it when the camera moved less than 0.005 over the ground but more than 0.1 along its own up axis since the last frame")]
    public bool MovedVertically;

    /// <summary>Camera position of the last frame.</summary>
    [FieldOffset(0x184)]
    [Source("1A495F0 subtracts it from the new camera position and stores that at the end")]
    public Vector3 LastCameraPosition;

    /// <summary>Vertical field of view of the last frame, in radians.</summary>
    [FieldOffset(0x190)]
    [Source("1A495F0 stores the FieldOfView of the view volume in it at the end")]
    public float LastFieldOfView;

    /// <summary>Direction the camera looked in the last frame.</summary>
    [FieldOffset(0x1A0)]
    [Source("1A495F0 works out the turn from it to the third row of the new camera matrix and stores that row at the end")]
    public Vector4 LastCameraForward;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    /// <summary>Not named yet. Seen: copied to GXSG::GXVisbTester+300; used in sub with GXSG::GXVisbTester+308; tested for 0.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Not named yet. Seen: sub GXSG::GXVisbTester+2F8; set to 0.</summary>
    [FieldOffset(0x308)]
    public ulong Unk_308;

    /// <summary>How far the camera turned up or down and sideways since the last frame, in radians.</summary>
    [FieldOffset(0x310)]
    [Source("1A495F0 stores twice the arcsine of the turn along the camera's right axis, then along its up axis, and compares them with 0.01 and 0.03")]
    public fixed float TurnAngles[2];

    /// <summary>Not named yet. Seen: passed as rcx to 1AFDF10; add 10h; tested for 0.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x330)]
    public ulong Unk_330;
}
