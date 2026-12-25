using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem+D410+8 points to at 0x130. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+D410+8+130")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXLightingSystem_130
{
    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
