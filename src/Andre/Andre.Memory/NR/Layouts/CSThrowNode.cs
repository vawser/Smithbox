using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSThrowNode</summary>
[GameClass("CS::CSThrowNode", Vtable = 0x2C149B0, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSThrowNode
{
    [FieldOffset(0x0)] public CSPairAnimNode Base;
    [FieldOffset(0x50)] public uint Unk_50;
    [FieldOffset(0x68)] public uint Unk_68;
    [FieldOffset(0x6C)] public uint Unk_6C;
    [FieldOffset(0x70)] public float Unk_70;
    [FieldOffset(0x74)] public float Unk_74;
    [FieldOffset(0x78)] public float Unk_78;
    [FieldOffset(0x7C)] public byte Unk_7C;

    /// <summary>Points to a CS::CSThrowSelfEsc</summary>
    [FieldOffset(0xB0)] public nint ThrowSelfEsc;
    [FieldOffset(0xC0)] public float Unk_C0;
    [FieldOffset(0xC4)] public byte Unk_C4;
    [FieldOffset(0xC5)] public byte Unk_C5;
    [FieldOffset(0x139)] public byte Unk_139;
    [FieldOffset(0x13A)] public byte Unk_13A;
    [FieldOffset(0x168)] public byte Unk_168;
}
