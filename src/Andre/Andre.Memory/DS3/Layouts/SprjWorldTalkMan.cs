using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjWorldTalkManImpl</summary>
[GameClass("NS_SPRJ::SprjWorldTalkManImpl", Vtable = 0x29B9338, Size = 0x2050)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2050)]
public unsafe struct SprjWorldTalkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x1FD0)]
    public byte Unk_1FD0;

    [FieldOffset(0x1FD4)]
    public uint Unk_1FD4;

    [FieldOffset(0x1FD8)]
    public byte Unk_1FD8;

    [FieldOffset(0x1FD9)]
    public byte Unk_1FD9;

    [FieldOffset(0x1FDC)]
    public uint Unk_1FDC;

    [FieldOffset(0x1FE0)]
    public uint Unk_1FE0;

    [FieldOffset(0x1FE8)]
    public float Unk_1FE8;

    [FieldOffset(0x1FEC)]
    public float Unk_1FEC;

    [FieldOffset(0x1FF0)]
    public float Unk_1FF0;

    [FieldOffset(0x1FF4)]
    public float Unk_1FF4;

    [FieldOffset(0x2010)]
    public Vector4 Unk_2010;

    [FieldOffset(0x2024)]
    public byte Unk_2024;

    [FieldOffset(0x2030)]
    public SprjEventTurnCtrl* EventTurnCtrl;

    [FieldOffset(0x2039)]
    public byte Unk_2039;

    [FieldOffset(0x203A)]
    public byte Unk_203A;

    [FieldOffset(0x203C)]
    public uint Unk_203C;

    [FieldOffset(0x2040)]
    public byte Unk_2040;

    [FieldOffset(0x2042)]
    public byte Unk_2042;

    [FieldOffset(0x2048)]
    public ulong Unk_2048;
}
