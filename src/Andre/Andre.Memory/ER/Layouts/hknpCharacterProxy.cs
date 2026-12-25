using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hknpCharacterProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCharacterProxy", Vtable = 0x2EEEBB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x155)]
public unsafe struct hknpCharacterProxy
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); points to a table of 1-byte steps (Float32).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with a calculation with hknpCharacterProxy+24; compared with a calculation with hknpCharacterProxy+20; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; passed as rcx to 1684500.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: address passed as rdx to 18AFB00; passed as r8 to C66340; passed as rdx to 188F420.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: points to an object: reads its +28 (UInt64); points to an object: reads its +B00 (UInt64); points to an object: reads its +180 (UInt64).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1682070; passed as xmm1 to 16A0EC0; used in addps with hknpCharacterProxy+C0.</summary>
    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    /// <summary>Not named yet. Seen: copied to hknpCharacterProxy+D0; passed as xmm0 to 18DE550; used in mulps with hknpCharacterProxy+B0.</summary>
    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    /// <summary>Not named yet. Seen: set to a calculation with hknpCharacterProxy+E0; address passed as r9 to 18DDDC0; addps hknpCharacterProxy+80.</summary>
    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    /// <summary>Not named yet. Seen: used in subps with hknpCharacterProxy+B0; set to hknpCharacterProxy+B0.</summary>
    [FieldOffset(0xD0)]
    public Vector4 Unk_D0;

    /// <summary>Not named yet. Seen: used in shufps with hknpCharacterProxy+E0; shufps hknpCharacterProxy+E0; set to 0.</summary>
    [FieldOffset(0xE0)]
    public float Unk_E0;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; points to a table of 8-byte steps (UInt64); is an index into a table.</summary>
    [FieldOffset(0xE8)]
    public nint Unk_E8;

    /// <summary>Not named yet. Seen: sub 1; tested for 0; set to 0.</summary>
    [FieldOffset(0xF0)]
    public uint Unk_F0;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0xF4)]
    public uint Unk_F4;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 8-byte steps (UInt8); points to an object: reads its +0 (UInt32).</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: is an index into a table; compared with a calculation with hknpCharacterProxy+104; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x100)]
    public uint Unk_100;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x104)]
    public uint Unk_104;

    /// <summary>Not named yet. Seen: set to the result of 1684BE0; passed as xmm2 to 18DCD70; mulss hknpCharacterProxy+108.</summary>
    [FieldOffset(0x108)]
    public float Unk_108;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x10C)]
    public uint Unk_10C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x110)]
    public uint Unk_110;

    /// <summary>Not named yet. Seen: address passed as r9 to 16840D0; address passed as r9 to 18DCD70; passed as xmm1 to 18B8BC0.</summary>
    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    /// <summary>Not named yet. Seen: used in addss with hknpCharacterProxy+134; mulss 0.5f; used in shufps with hknpCharacterProxy+130.</summary>
    [FieldOffset(0x130)]
    public float Unk_130;

    /// <summary>Not named yet. Seen: addss hknpCharacterProxy+130.</summary>
    [FieldOffset(0x134)]
    public float Unk_134;

    /// <summary>Not named yet. Seen: mulss hknpCharacterProxy+138; used in mulss with hknpCharacterProxy+138.</summary>
    [FieldOffset(0x138)]
    public float Unk_138;

    /// <summary>Not named yet. Seen: passed as rdx to 16840D0; used in add with a calculation with hknpCharacterProxy+20; add Ah.</summary>
    [FieldOffset(0x13C)]
    public uint Unk_13C;

    /// <summary>Not named yet. Seen: shufps hknpCharacterProxy+140; used in shufps with hknpCharacterProxy+140.</summary>
    [FieldOffset(0x140)]
    public float Unk_140;

    [FieldOffset(0x144)]
    public float Unk_144;

    /// <summary>Not named yet. Seen: used in shufps with hknpCharacterProxy+148; shufps hknpCharacterProxy+148.</summary>
    [FieldOffset(0x148)]
    public float Unk_148;

    /// <summary>Not named yet. Seen: passed as xmm1 to 18DDD50.</summary>
    [FieldOffset(0x14C)]
    public float Unk_14C;

    [FieldOffset(0x150)]
    public uint Unk_150;

    [FieldOffset(0x154)]
    public byte Unk_154;
}
