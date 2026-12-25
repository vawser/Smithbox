using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTestNode</summary>
[GameClass("GXSG::GXVisbTestNode", Vtable = 0x304E178, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GXVisbTestNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; passed as r8 to 1EBD430.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rcx to 1A63A90; passed as r8 to 1BF3A10 sets up or destroys GXSG::GXVisbTestNode; set to argument r8.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +180 (UInt32); points to an object: reads its +17F (UInt8); points to an object: reads its +B0 (Float32).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: copied to GXSG::GXVisbTestNode+38; points to a table of 8-byte steps (UInt64); compared with GXSG::GXVisbTestNode+38.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with GXSG::GXVisbTestNode+30; compared with a calculation with GXSG::GXVisbTestNode+30; sub GXSG::GXVisbTestNode+30.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (cmovg GXSG::GXVisbTestNode+4C).</summary>
    [FieldOffset(0x4C)]
    public uint Unk_4C;

    /// <summary>Not named yet. Seen: set to a calculation with GXSG::GXSgNumTreeNode+C0; set to a calculation with GXSG::GXVisbTestNode+90; shufps a calculation with GXSG::GXVisbTestNode+60.</summary>
    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    /// <summary>Not named yet. Seen: passed as rdx to 1A63A90; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: bits -4 tested; compared with 1; tested for 0.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Not named yet. Seen: address passed as rdx to 1BF5530; address passed as rdx to 1EFCAC0; used in subps with GXSG::GXSgNumTreeNode+C0.</summary>
    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    /// <summary>Not named yet. Seen: set to a calculation with GXSG::GXSgNumTreeNode+C0; set to a calculation with GXSG::GXVisbTestNode+90; set to 0.</summary>
    [FieldOffset(0xB0)]
    public float Unk_B0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xB4)]
    public float Unk_B4;

    /// <summary>Not named yet. Seen: compared with 0; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
