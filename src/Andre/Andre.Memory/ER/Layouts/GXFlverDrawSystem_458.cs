using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXFlverDrawSystem points to at 0x458. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXFlverDrawSystem+458")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXFlverDrawSystem_458
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
