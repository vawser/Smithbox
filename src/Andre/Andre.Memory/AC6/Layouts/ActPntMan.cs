using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>ActPntMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("ActPntMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2439)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x10)]
    public ActPntMan_10* Unk_10;

    [FieldOffset(0x18)]
    public ActPntMan_10* Unk_18;

    [FieldOffset(0x20)]
    public ActPntMan_10* Unk_20;

    [FieldOffset(0x2438)]
    public byte Unk_2438;
}
