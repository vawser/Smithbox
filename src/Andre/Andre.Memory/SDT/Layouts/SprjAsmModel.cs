using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAsmModel</summary>
[GameClass("NS_SPRJ::SprjAsmModel", Vtable = 0x2B30238, Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct SprjAsmModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: add 410h; set to argument rdx.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to NS_SPRJ::ChrCtrl+130 ModelMatrix; address passed as rdx to 23594E0; address passed as rdx to F87630.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: set to NS_SPRJ::ChrCtrl+140 ModelMatrix+10; shufps NS_SPRJ::SprjAsmModel+30; used in shufps with NS_SPRJ::SprjAsmModel+30.</summary>
    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    /// <summary>Not named yet. Seen: set to NS_SPRJ::ChrCtrl+150 ModelMatrix+20; used in shufps with NS_SPRJ::SprjAsmModel+40; shufps NS_SPRJ::SprjAsmModel+40.</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public SprjFD4MdlMtx MdlMtx;

    [FieldOffset(0x70)]
    public SprjFD4MdlMtx MdlMtx_70;

    /// <summary>Not named yet. Seen: passed as rdx to F145A0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: passed as xmm0 to F182A0.</summary>
    [FieldOffset(0x98)]
    public Vector4 Unk_98;

    /// <summary>Not named yet. Seen: passed as xmm1 to F182A0.</summary>
    [FieldOffset(0xA8)]
    public Vector4 Unk_A8;

    /// <summary>Not named yet. Seen: passed as xmm0 to F18260.</summary>
    [FieldOffset(0xB8)]
    public Vector4 Unk_B8;

    /// <summary>Not named yet. Seen: passed as xmm1 to F18260.</summary>
    [FieldOffset(0xC8)]
    public Vector4 Unk_C8;

    /// <summary>Not named yet. Seen: passed as xmm0 to A291F0; passed as xmm1 to F14500; set to 0.</summary>
    [FieldOffset(0xD8)]
    public float Unk_D8;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjModel+174; passed as rdx to F14520; set to NS_SPRJ::SprjModel+174.</summary>
    [FieldOffset(0xDC)]
    public byte Unk_DC;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjModel+175; passed as rdx to F14580; set to NS_SPRJ::SprjModel+175.</summary>
    [FieldOffset(0xDD)]
    public byte Unk_DD;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjModel+177; passed as rdx to F144E0; set to NS_SPRJ::SprjModel+177.</summary>
    [FieldOffset(0xDE)]
    public byte Unk_DE;

    /// <summary>Not named yet. Seen: compared with argument rdx; is an index into a table; passed as r8 to F14490.</summary>
    [FieldOffset(0xE0)]
    public uint Unk_E0;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt64); points to a table of 1-byte steps (UInt8).</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: is an index into a table; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: or NS_SPRJ::SprjAsmModel+108; set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: or 8000h; or 200000h; or 40h.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and 7Fh); compared with 80h; and 7Fh.</summary>
    [FieldOffset(0x110)]
    public byte Unk_110;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and FBh); changed by a calculation with itself (or 2); bits 4 tested.</summary>
    [FieldOffset(0x111)]
    public byte Unk_111;

    /// <summary>vtable of an embedded NS_SPRJ::SprjFD4ModelDrawParam, whose own fields aren't traced</summary>
    [FieldOffset(0x118)]
    public nint ModelDrawParam;

    /// <summary>Not named yet. Seen: set to a calculation with NS_SPRJ::SprjModel+15C; compared with a calculation with NS_SPRJ::SprjModel+15C; passed as xmm1 to F144F0.</summary>
    [FieldOffset(0x180)]
    public float Unk_180;

    /// <summary>Not named yet. Seen: passed as xmm1 to F145E0.</summary>
    [FieldOffset(0x184)]
    public float Unk_184;

    /// <summary>Not named yet. Seen: passed as xmm1 to F14560; set to 0.</summary>
    [FieldOffset(0x188)]
    public float Unk_188;

    /// <summary>Not named yet. Seen: passed as xmm1 to F14590.</summary>
    [FieldOffset(0x18C)]
    public float Unk_18C;

    /// <summary>Not named yet. Seen: set to argument xmm1; set to 1f.</summary>
    [FieldOffset(0x190)]
    public float Unk_190;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subss a calculation with NS_SPRJ::SprjAsmModel+190); passed as xmm1 to F144C0; subss a calculation with NS_SPRJ::SprjAsmModel+190.</summary>
    [FieldOffset(0x194)]
    public float Unk_194;

    /// <summary>Not named yet. Seen: addss a calculation with NS_SPRJ::SprjAsmModel+20; mulss 0.2f; set to 0.</summary>
    [FieldOffset(0x244)]
    public float Unk_244;
}
