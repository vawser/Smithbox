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

    /// <summary>Points to a CS::CSThrowSelfEsc</summary>
    [FieldOffset(0xB0)] public nint ThrowSelfEsc;
    [FieldOffset(0xC0)] public float Unk_C0;
    [FieldOffset(0xC4)] public byte Unk_C4;
    [FieldOffset(0x168)] public byte Unk_168;
}
