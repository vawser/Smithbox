using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::NetworkManipulator points to at 0xC0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::NetworkManipulator+C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18C)]
public unsafe struct NetworkManipulator_C0
{
    /// <summary>Not named yet. Seen: compared with 1; passed as rdx to 4F4B00; tested for 0.</summary>
    [FieldOffset(0x0)]
    public byte Unk_0;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: mulss 0f.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: copied to CS::NetworkManipulator+200 LastStateTime; returned by 4F5480; asked for through 4F5480 by 3B2D10.</summary>
    [FieldOffset(0x18)]
    public float Unk_18;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    /// <summary>Not named yet. Seen: used in xor with a calculation with CS::NetworkManipulator+C0+50; xor a calculation with CS::NetworkManipulator+C0+4C; shl Ch.</summary>
    [FieldOffset(0x4C)]
    public uint Unk_4C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (xor CS::NetworkManipulator+C0+50); shl Fh; used in xor with a calculation with CS::NetworkManipulator+C0+50.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: shr 4; xor a calculation with CS::NetworkManipulator+C0+54.</summary>
    [FieldOffset(0x54)]
    public uint Unk_54;

    /// <summary>Not named yet. Seen: returned by 4F5460.</summary>
    [FieldOffset(0x5C)]
    public Vector4 Unk_5C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    /// <summary>Not named yet. Seen: and 1.</summary>
    [FieldOffset(0x81)]
    public byte Unk_81;

    /// <summary>Not named yet. Seen: set to a calculation with CS::NetworkManipulator+C0+180; points to an object: reads its +0 (Float32); points to an object: reads its +8 (Float32).</summary>
    [FieldOffset(0x160)]
    public float Unk_160;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::NetworkManipulator+C0+164); set to a calculation with CS::NetworkManipulator+C0+184; used in addss with CS::NetworkManipulator+C0+184.</summary>
    [FieldOffset(0x164)]
    public float Unk_164;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::NetworkManipulator+C0+168); set to a calculation with CS::NetworkManipulator+C0+188; used in addss with CS::NetworkManipulator+C0+188.</summary>
    [FieldOffset(0x168)]
    public float Unk_168;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (Float32); points to an object: reads its +0 (Float32); points to an object: reads its +8 (Float32).</summary>
    [FieldOffset(0x170)]
    public Vector4 Unk_170;

    /// <summary>Not named yet. Seen: set to a calculation with a calculation with a calculation with the result of 26A25B0; addss CS::NetworkManipulator+C0+160.</summary>
    [FieldOffset(0x180)]
    public float Unk_180;

    /// <summary>Not named yet. Seen: addss CS::NetworkManipulator+C0+164.</summary>
    [FieldOffset(0x184)]
    public float Unk_184;

    /// <summary>Not named yet. Seen: addss CS::NetworkManipulator+C0+168.</summary>
    [FieldOffset(0x188)]
    public float Unk_188;
}
