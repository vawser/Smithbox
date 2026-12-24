using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMouseManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMouseManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x31)]
public unsafe struct CSMouseMan
{
    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x30)]
    public byte Unk_30;
}
