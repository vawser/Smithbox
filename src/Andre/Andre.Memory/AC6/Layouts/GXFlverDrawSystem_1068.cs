using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXFlverDrawSystem points to at 0x1068. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXFlverDrawSystem+1068")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXFlverDrawSystem_1068
{
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
