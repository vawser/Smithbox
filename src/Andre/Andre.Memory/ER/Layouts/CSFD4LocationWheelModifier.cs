using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationWheelModifier</summary>
[GameClass("CS::CSFD4LocationWheelModifier", Vtable = 0x2B72F90, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSFD4LocationWheelModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B50DB0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: copied to CS::CSFD4LocationWheelModifier+78; points to a table of 8-byte steps (Packed128_Float32); is an index into a table.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with argument rdx; returned by B51070; sub CS::CSFD4LocationWheelModifier+70.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: compared with CS::CSFD4LocationWheelModifier+78; sub CS::CSFD4LocationWheelModifier+70; sub CS::CSFD4LocationWheelModifier+78.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;

    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    /// <summary>Not named yet. Seen: compared with 0; set through 876491 to CS::CSChrWheelRotModule+90, by 48B950; set to argument rdx.</summary>
    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
