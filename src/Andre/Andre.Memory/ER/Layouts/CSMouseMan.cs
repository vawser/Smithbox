using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMouseManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMouseManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32)]
public unsafe struct CSMouseMan
{
    /// <summary>Not named yet. Seen: compared with 0; compared with the result of E46810.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: copied to CS::CSMouseManImp+4.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0xC)]
    public byte Unk_C;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSPcKeyConfigImp+880 MouseSensitivity.</summary>
    [FieldOffset(0x10)]
    public float Unk_10;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::CSPcKeyConfigImp+880 MouseSensitivity; used in subss with CS::CSMouseManImp+18.</summary>
    [FieldOffset(0x14)]
    public float Unk_14;

    /// <summary>Not named yet. Seen: subss CS::CSMouseManImp+14.</summary>
    [FieldOffset(0x18)]
    public float Unk_18;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::CSPcKeyConfigImp+884 TargetSwitchThreshold; used in subss with CS::CSMouseManImp+20.</summary>
    [FieldOffset(0x1C)]
    public float Unk_1C;

    /// <summary>Not named yet. Seen: subss CS::CSMouseManImp+1C.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSMouseManImp+24); set to 0; set to 0.5f.</summary>
    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Not named yet. Seen: compared with 0; returned by E21A50; asked for through E21A50 by 759BA0.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    /// <summary>Not named yet. Seen: compared with the result of 501911D; compared with 0; set to 0.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;
}
