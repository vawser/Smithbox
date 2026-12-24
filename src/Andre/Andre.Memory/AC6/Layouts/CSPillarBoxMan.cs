using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPillarBoxMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPillarBoxMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E)]
public unsafe struct CSPillarBoxMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public float Unk_8;
    [FieldOffset(0x24)] public float Unk_24;
    [FieldOffset(0x2C)] public byte Unk_2C;
    [FieldOffset(0x2D)] public byte Unk_2D;
}
