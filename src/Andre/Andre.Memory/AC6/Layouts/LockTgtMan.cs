using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>LockTgtMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("LockTgtMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C36)]
public unsafe struct LockTgtMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x3030)]
    public ulong Unk_3030;

    [FieldOffset(0x3038)]
    public ulong Unk_3038;

    [FieldOffset(0x3040)]
    public ulong Unk_3040;

    [FieldOffset(0x3048)]
    public ulong Unk_3048;

    [FieldOffset(0x3050)]
    public ulong Unk_3050;

    [FieldOffset(0x3180)]
    public byte Unk_3180;

    [FieldOffset(0x3181)]
    public byte Unk_3181;

    [FieldOffset(0x3182)]
    public byte Unk_3182;

    [FieldOffset(0x3183)]
    public byte Unk_3183;

    [FieldOffset(0x3184)]
    public byte Unk_3184;

    [FieldOffset(0x3185)]
    public byte Unk_3185;

    [FieldOffset(0x3190)]
    public float Unk_3190;

    [FieldOffset(0x3198)]
    public byte Unk_3198;

    [FieldOffset(0x3199)]
    public byte Unk_3199;

    [FieldOffset(0x31A0)]
    public ulong Unk_31A0;

    [FieldOffset(0x31B4)]
    public byte Unk_31B4;

    [FieldOffset(0x31B5)]
    public byte Unk_31B5;

    [FieldOffset(0x31C0)]
    public ulong Unk_31C0;

    [FieldOffset(0x3228)]
    public ulong Unk_3228;

    [FieldOffset(0x3238)]
    public byte Unk_3238;

    [FieldOffset(0x3239)]
    public byte Unk_3239;

    [FieldOffset(0x323B)]
    public byte Unk_323B;

    [FieldOffset(0x323C)]
    public float Unk_323C;

    [FieldOffset(0x3240)]
    public byte Unk_3240;

    [FieldOffset(0x3244)]
    public float Unk_3244;

    [FieldOffset(0x3250)]
    public byte Unk_3250;

    [FieldOffset(0x3251)]
    public byte Unk_3251;

    [FieldOffset(0x3252)]
    public byte Unk_3252;

    [FieldOffset(0x3253)]
    public byte Unk_3253;

    [FieldOffset(0x3254)]
    public uint Unk_3254;

    [FieldOffset(0x3258)]
    public float Unk_3258;

    [FieldOffset(0x3268)]
    public byte Unk_3268;

    [FieldOffset(0x3269)]
    public byte Unk_3269;

    [FieldOffset(0x326A)]
    public byte Unk_326A;

    [FieldOffset(0x326B)]
    public byte Unk_326B;

    [FieldOffset(0x326C)]
    public byte Unk_326C;

    [FieldOffset(0x326D)]
    public byte Unk_326D;

    [FieldOffset(0x326E)]
    public byte Unk_326E;

    [FieldOffset(0x326F)]
    public byte Unk_326F;

    [FieldOffset(0x3270)]
    public byte Unk_3270;

    [FieldOffset(0x3271)]
    public byte Unk_3271;

    [FieldOffset(0x3272)]
    public byte Unk_3272;

    [FieldOffset(0x3273)]
    public byte Unk_3273;

    [FieldOffset(0x3274)]
    public byte Unk_3274;

    [FieldOffset(0x3275)]
    public byte Unk_3275;

    [FieldOffset(0x3276)]
    public byte Unk_3276;

    [FieldOffset(0x3277)]
    public byte Unk_3277;

    [FieldOffset(0x3278)]
    public byte Unk_3278;

    [FieldOffset(0x327C)]
    public float Unk_327C;

    [FieldOffset(0x3280)]
    public uint Unk_3280;

    [FieldOffset(0x3284)]
    public float Unk_3284;

    [FieldOffset(0x3294)]
    public float Unk_3294;

    [FieldOffset(0x32A0)]
    public float Unk_32A0;

    [FieldOffset(0x32AC)]
    public float Unk_32AC;

    [FieldOffset(0x32B8)]
    public float Unk_32B8;

    [FieldOffset(0x32C4)]
    public float Unk_32C4;

    [FieldOffset(0x32D0)]
    public float Unk_32D0;

    [FieldOffset(0x333C)]
    public uint Unk_333C;

    [FieldOffset(0x5B30)]
    public float Unk_5B30;

    [FieldOffset(0x5B34)]
    public float Unk_5B34;

    [FieldOffset(0x5B48)]
    public float Unk_5B48;

    [FieldOffset(0x5B50)]
    public float Unk_5B50;

    [FieldOffset(0x5B5C)]
    public byte Unk_5B5C;

    [FieldOffset(0x5B60)]
    public float Unk_5B60;

    [FieldOffset(0x5B64)]
    public float Unk_5B64;

    [FieldOffset(0x5B68)]
    public float Unk_5B68;

    [FieldOffset(0x5B70)]
    public Vector4 Unk_5B70;

    [FieldOffset(0x5B80)]
    public uint Unk_5B80;

    [FieldOffset(0x5B84)]
    public float Unk_5B84;

    [FieldOffset(0x5B88)]
    public float Unk_5B88;

    [FieldOffset(0x5B90)]
    public Vector4 Unk_5B90;

    [FieldOffset(0x5BA0)]
    public float Unk_5BA0;

    [FieldOffset(0x5BA4)]
    public float Unk_5BA4;

    [FieldOffset(0x5BA8)]
    public float Unk_5BA8;

    [FieldOffset(0x5BAC)]
    public uint Unk_5BAC;

    [FieldOffset(0x5BB0)]
    public uint Unk_5BB0;

    [FieldOffset(0x5BB4)]
    public float Unk_5BB4;

    [FieldOffset(0x5BB8)]
    public float Unk_5BB8;

    [FieldOffset(0x5BBC)]
    public float Unk_5BBC;

    [FieldOffset(0x5BC0)]
    public float Unk_5BC0;

    [FieldOffset(0x5BC4)]
    public float Unk_5BC4;

    [FieldOffset(0x5BC8)]
    public float Unk_5BC8;

    [FieldOffset(0x5BD0)]
    public float Unk_5BD0;

    [FieldOffset(0x5BDC)]
    public float Unk_5BDC;

    [FieldOffset(0x5BE4)]
    public float Unk_5BE4;

    [FieldOffset(0x5BF0)]
    public float Unk_5BF0;

    [FieldOffset(0x5BF4)]
    public float Unk_5BF4;

    [FieldOffset(0x5BFC)]
    public float Unk_5BFC;

    [FieldOffset(0x5C00)]
    public float Unk_5C00;

    [FieldOffset(0x5C08)]
    public uint Unk_5C08;

    [FieldOffset(0x5C0C)]
    public uint Unk_5C0C;

    [FieldOffset(0x5C10)]
    public float Unk_5C10;

    [FieldOffset(0x5C14)]
    public float Unk_5C14;

    [FieldOffset(0x5C24)]
    public byte Unk_5C24;

    [FieldOffset(0x5C25)]
    public byte Unk_5C25;

    [FieldOffset(0x5C26)]
    public byte Unk_5C26;

    [FieldOffset(0x5C28)]
    public byte Unk_5C28;

    [FieldOffset(0x5C29)]
    public byte Unk_5C29;

    [FieldOffset(0x5C2A)]
    public byte Unk_5C2A;

    [FieldOffset(0x5C2B)]
    public byte Unk_5C2B;

    [FieldOffset(0x5C2C)]
    public byte Unk_5C2C;

    [FieldOffset(0x5C2F)]
    public byte Unk_5C2F;

    [FieldOffset(0x5C31)]
    public byte Unk_5C31;

    [FieldOffset(0x5C32)]
    public byte Unk_5C32;

    [FieldOffset(0x5C34)]
    public byte Unk_5C34;

    [FieldOffset(0x5C35)]
    public byte Unk_5C35;
}
