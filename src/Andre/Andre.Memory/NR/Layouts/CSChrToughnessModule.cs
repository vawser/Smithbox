using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrToughnessModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrToughnessModule", Vtable = 0x2C14C90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E)]
public unsafe struct CSChrToughnessModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public float Unk_10;
    [FieldOffset(0x18)] public float Unk_18;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x28)] public byte Unk_28;
    [FieldOffset(0x29)] public byte Unk_29;
    [FieldOffset(0x2A)] public byte Unk_2A;
    [FieldOffset(0x2B)] public byte Unk_2B;
    [FieldOffset(0x2D)] public byte Unk_2D;
}
