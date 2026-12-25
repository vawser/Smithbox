using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSChrAsmModelIns points to at 0x3A8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSChrAsmModelIns+3A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4)]
public unsafe struct CSChrAsmModelIns_3A8
{
    /// <summary>Not named yet. Seen: nop.</summary>
    [FieldOffset(0x0)]
    public uint Unk_0;
}
