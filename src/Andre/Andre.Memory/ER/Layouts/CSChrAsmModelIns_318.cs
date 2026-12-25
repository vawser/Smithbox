using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSChrAsmModelIns points to at 0x318. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSChrAsmModelIns+318")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSChrAsmModelIns_318
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
