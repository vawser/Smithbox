using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldTalkManImpl</summary>
[GameClass("CS::CSWorldTalkManImpl", Vtable = 0x2C05DB0, Size = 0x9360)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9360)]
public unsafe struct CSWorldTalkMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public int Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x92B0)] public uint Unk_92B0;
    [FieldOffset(0x92B8)] public CSWorldDynamicTalk* WorldDynamicTalk;
    [FieldOffset(0x92C0)] public byte Unk_92C0;
    [FieldOffset(0x92C4)] public uint Unk_92C4;
    [FieldOffset(0x92C8)] public byte Unk_92C8;
    [FieldOffset(0x92C9)] public byte Unk_92C9;
    [FieldOffset(0x92D0)] public uint Unk_92D0;
    [FieldOffset(0x92D8)] public ulong Unk_92D8;
    [FieldOffset(0x92EC)] public float Unk_92EC;
    [FieldOffset(0x92F0)] public float Unk_92F0;
    [FieldOffset(0x9300)] public Vector4 Unk_9300;
    [FieldOffset(0x9320)] public CSEventTurnCtrl* EventTurnCtrl;
    [FieldOffset(0x9330)] public ulong Unk_9330;
    [FieldOffset(0x9338)] public ulong Unk_9338;
    [FieldOffset(0x934A)] public byte Unk_934A;
    [FieldOffset(0x9350)] public ulong Unk_9350;
}
