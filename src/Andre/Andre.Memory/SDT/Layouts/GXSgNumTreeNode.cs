using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgNumTreeNode</summary>
[GameClass("GXSG::GXSgNumTreeNode", Vtable = 0x3263A68, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct GXSgNumTreeNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to GXBS::GXFailoverAllocator+10 (GXBS::GXFailoverAllocator*); set to a pointer to DLKR::DLAllocator+0 (on GXBS::GXFailoverAllocator); passed as rdx to 381190 sets up or destroys GXSG::GXSgNumTreeNode.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: reads its +20 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to the result of 386760; compared with 0; points to an object: reads its +88 (UInt32).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3856D0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgNumTreeNode+38; points to a table of 8-byte steps (UInt64); compared with GXSG::GXSgNumTreeNode+38.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSG::GXSgNumTreeNode+30; compared with GXSG::GXSgNumTreeNode+30; points to an object: reads its +FFFFFFFFFFFFFFF8 (UInt64).</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgNumTreeNode+38; sub GXSG::GXSgNumTreeNode+30; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgNumTreeNode+58; set to the result of 3859C0; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgNumTreeNode+50; compared with a calculation with GXSG::GXSgNumTreeNode+50; passed as rdx to 386230.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgNumTreeNode+58; sub GXSG::GXSgNumTreeNode+50; sub GXSG::GXSgNumTreeNode+58.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (shufps a calculation with GXSG::GXSgNumTreeNode+70); shufps a calculation with GXSG::GXSgNumTreeNode+70; cmpps GXSG::GXSgNumTreeNode+80.</summary>
    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (shufps a calculation with GXSG::GXSgNumTreeNode+80); shufps a calculation with GXSG::GXSgNumTreeNode+80; used in cmpps with GXSG::GXSgNumTreeNode+70.</summary>
    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgNumTreeNode+B0; changed by a calculation with itself (shufps a calculation with GXSG::GXSgNumTreeNode+90); cmpps GXSG::GXSgNumTreeNode+A0.</summary>
    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgNumTreeNode+C0; changed by a calculation with itself (shufps a calculation with GXSG::GXSgNumTreeNode+A0); changed by a calculation with itself (addps GXSG::GXSgNumTreeNode+A0).</summary>
    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;

    /// <summary>Not named yet. Seen: copied to GXSG::GXVisbTestNode+90 BoundsMin; changed by a calculation with itself (shufps a calculation with GXSG::GXSgNumTreeNode+B0); changed by a calculation with itself (addps GXSG::GXSgNumTreeNode+B0).</summary>
    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    /// <summary>Not named yet. Seen: copied to GXSG::GXVisbTestNode+A0 BoundsMax; changed by a calculation with itself (shufps a calculation with GXSG::GXSgNumTreeNode+C0); passed as xmm1 to 3876E0.</summary>
    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    /// <summary>Not named yet. Seen: set to a calculation with GXSG::GXSgNumTreeNode+80.</summary>
    [FieldOffset(0xD0)]
    public float Unk_D0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss GXSG::GXSgNumTreeNode+D4).</summary>
    [FieldOffset(0xD4)]
    public float Unk_D4;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss GXSG::GXSgNumTreeNode+D8).</summary>
    [FieldOffset(0xD8)]
    public float Unk_D8;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss GXSG::GXSgNumTreeNode+DC).</summary>
    [FieldOffset(0xDC)]
    public float Unk_DC;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgNumTreeNode+E8; address passed as r8 to 121650; or.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgNumTreeNode+E8; address passed as r8 to 121650; or.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgNumTreeNode+F4; returned by 381620; passed as xmm0 to 23313CC.</summary>
    [FieldOffset(0xF0)]
    public float Unk_F0;

    /// <summary>Not named yet. Seen: compared with argument xmm1; set to GXSG::GXSgNumTreeNode+F0; set to argument xmm1.</summary>
    [FieldOffset(0xF4)]
    public float Unk_F4;

    /// <summary>Not named yet. Seen: compared with 14h; address passed as r8 to 121650; set through 381190 to a calculation with GXSG::GXSgNumTreeNode+F8, by 382460.</summary>
    [FieldOffset(0xF8)]
    public uint Unk_F8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0xFC)]
    public byte Unk_FC;

    /// <summary>Not named yet. Seen: tested for 0; set to 2; set to 0.</summary>
    [FieldOffset(0x100)]
    public uint Unk_100;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;
}
