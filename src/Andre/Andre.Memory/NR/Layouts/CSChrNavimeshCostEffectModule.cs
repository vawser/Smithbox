using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrNavimeshCostEffectModule. Its size isn't known: the struct ends at the last field found. Marks the area around the character on the navmesh, so that AI paths avoid it</summary>
[GameClass("CS::CSChrNavimeshCostEffectModule", Vtable = 0x2C13548)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD4)]
public unsafe struct CSChrNavimeshCostEffectModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;

    [FieldOffset(0x60)]
    public byte Unk_60;

    [FieldOffset(0x61)]
    public byte Unk_61;

    [FieldOffset(0x62)]
    public byte Unk_62;

    [FieldOffset(0x63)]
    public byte Unk_63;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>The character marks nothing.</summary>
    [FieldOffset(0xC0)]
    [Source("function 45E5E0 sets it while a special effect with state info 354 is active")]
    public bool IsMarkingDisabled;

    [FieldOffset(0xC2)]
    public byte Unk_C2;

    /// <summary>Time in seconds until the mark is removed.</summary>
    [FieldOffset(0xC4)]
    [Source("function 45E5E0 counts it down from 1 while IsMarkingDisabled is set")]
    public float DisableTimer;

    /// <summary>
    /// Shape cut out of the navmesh.<br/>
    /// Points to a hkaiPointCloudSilhouetteGenerator<br/>
    /// </summary>
    [FieldOffset(0xC8)]
    [Source("constructor, handed to the AI world")]
    public nint SilhouetteGenerator;

    [FieldOffset(0xD0)]
    public uint Unk_D0;
}
