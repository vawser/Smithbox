using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::NetworkManipulator points to at 0xC0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::NetworkManipulator+C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24C)]
public unsafe struct NetworkManipulator_C0
{
    /// <summary>Not named yet. Seen: compared with 1; tested for 0.</summary>
    [FieldOffset(0x0)]
    public uint Unk_0;

    /// <summary>Not named yet. Seen: address passed as rdx to 61F420; and 1FFFh; shr Dh.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: mulss 0f.</summary>
    [FieldOffset(0x14)]
    public ushort Unk_14;

    /// <summary>Not named yet. Seen: mulss 0f.</summary>
    [FieldOffset(0x16)]
    public ushort Unk_16;

    /// <summary>Not named yet. Seen: address passed as rcx to 4E9830; copied to another object.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: shl 11h.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: used in xor with a calculation with CS::NetworkManipulator+C0+38; shl Ch.</summary>
    [FieldOffset(0x34)]
    public uint Unk_34;

    /// <summary>Not named yet. Seen: shl Fh; shr 19h; shl 7.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: shr 4.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: returned by 4E99E0.</summary>
    [FieldOffset(0x44)]
    public uint Unk_44;

    /// <summary>Not named yet. Seen: returned by 4E96F0; copied to another object; asked for through 4E96F0 by 3D6940.</summary>
    [FieldOffset(0x48)]
    public ushort Unk_48;

    /// <summary>Not named yet. Seen: returned by 4E9810; passed as xmm0 to 438900; passed as rdx to 438900.</summary>
    [FieldOffset(0x4A)]
    public ushort Unk_4A;

    /// <summary>Not named yet. Seen: returned by 4E96D0; passed as xmm0 to 25FF90; copied to another object.</summary>
    [FieldOffset(0x4C)]
    public uint Unk_4C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::NetworkManipulator+C0+240); set to a calculation with CS::NetworkManipulator+C0+240; addss CS::NetworkManipulator+C0+240.</summary>
    [FieldOffset(0x150)]
    public float Unk_150;

    /// <summary>Not named yet. Seen: set to a calculation with CS::NetworkManipulator+C0+244; used in addss with CS::NetworkManipulator+C0+244.</summary>
    [FieldOffset(0x154)]
    public float Unk_154;

    /// <summary>Not named yet. Seen: set to a calculation with CS::NetworkManipulator+C0+248; used in addss with CS::NetworkManipulator+C0+248.</summary>
    [FieldOffset(0x158)]
    public float Unk_158;

    [FieldOffset(0x164)]
    public float Unk_164;

    /// <summary>Not named yet. Seen: used in addss with CS::NetworkManipulator+C0+150; addss CS::NetworkManipulator+C0+150.</summary>
    [FieldOffset(0x240)]
    public float Unk_240;

    /// <summary>Not named yet. Seen: addss CS::NetworkManipulator+C0+154.</summary>
    [FieldOffset(0x244)]
    public float Unk_244;

    /// <summary>Not named yet. Seen: addss CS::NetworkManipulator+C0+158.</summary>
    [FieldOffset(0x248)]
    public float Unk_248;
}
