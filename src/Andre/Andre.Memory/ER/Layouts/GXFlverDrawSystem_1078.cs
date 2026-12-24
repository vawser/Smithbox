using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXFlverDrawSystem points to at 0x1078. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXFlverDrawSystem+1078")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXFlverDrawSystem_1078
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>vtable of an embedded GXBS::IGXShaderRepository, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint IGXShaderRepository;
}
