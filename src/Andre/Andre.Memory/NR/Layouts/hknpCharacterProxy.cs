using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hknpCharacterProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCharacterProxy", Vtable = 0x2FC1D10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x155)]
public unsafe struct hknpCharacterProxy
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (Float32); address passed as rdx to 181BD20.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with a calculation with hknpCharacterProxy+24; passed as r9 to 6DB934D; passed as r9 to 181BD20.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; passed as rcx to 181B9E0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rdx to 6F3F512; address passed as rdx to 2969E9; passed as rdx to 1A1CE00.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: compared with argument rdx; returned by D9E9B0; passed as xmm0 to 2153380.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: points to an object: reads its +28 (UInt64); points to an object: reads its +A88 (UInt32); points to an object: reads its +180 (UInt64).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as xmm0 to 18195E0; passed as xmm1 to 18386F0; copied to another object.</summary>
    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    /// <summary>Not named yet. Seen: subps hknpCharacterProxy+D0; copied to another object.</summary>
    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    /// <summary>Not named yet. Seen: set to a calculation with hknpCharacterProxy+E0; used in mulps with a calculation with hknpCharacterProxy+E0.</summary>
    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    /// <summary>Not named yet. Seen: used in subps with hknpCharacterProxy+B0.</summary>
    [FieldOffset(0xD0)]
    public Vector4 Unk_D0;

    /// <summary>Not named yet. Seen: used in shufps with hknpCharacterProxy+E0; shufps hknpCharacterProxy+E0.</summary>
    [FieldOffset(0xE0)]
    public float Unk_E0;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); is an index into a table; passed as rdx to 182A690.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: sub 1; tested for 0; set to 0.</summary>
    [FieldOffset(0xF0)]
    public uint Unk_F0;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0xF4)]
    public uint Unk_F4;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 8-byte steps (UInt8); points to an object: reads its +4 (UInt32).</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); compared with a calculation with hknpCharacterProxy+104.</summary>
    [FieldOffset(0x100)]
    public uint Unk_100;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x104)]
    public uint Unk_104;

    /// <summary>Not named yet. Seen: passed as xmm2 to 1A6C4B0.</summary>
    [FieldOffset(0x108)]
    public float Unk_108;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x10C)]
    public uint Unk_10C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x110)]
    public uint Unk_110;

    /// <summary>Not named yet. Seen: used in minss with a calculation with hknpCharacterProxy+130; used in addss with hknpCharacterProxy+134.</summary>
    [FieldOffset(0x130)]
    public float Unk_130;

    /// <summary>Not named yet. Seen: addss hknpCharacterProxy+130.</summary>
    [FieldOffset(0x134)]
    public float Unk_134;

    /// <summary>Not named yet. Seen: mulss hknpCharacterProxy+138; used in mulss with hknpCharacterProxy+138.</summary>
    [FieldOffset(0x138)]
    public float Unk_138;

    /// <summary>Not named yet. Seen: passed as rdx to 181B5C0.</summary>
    [FieldOffset(0x13C)]
    public uint Unk_13C;

    /// <summary>Not named yet. Seen: used in shufps with hknpCharacterProxy+148; shufps hknpCharacterProxy+148.</summary>
    [FieldOffset(0x148)]
    public float Unk_148;

    /// <summary>Not named yet. Seen: passed as xmm1 to 1A6D480.</summary>
    [FieldOffset(0x14C)]
    public float Unk_14C;

    [FieldOffset(0x154)]
    public byte Unk_154;
}
