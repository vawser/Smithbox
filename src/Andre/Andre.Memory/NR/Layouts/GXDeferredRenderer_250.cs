using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem+DA50 points to at 0x250. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+DA50+250")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXDeferredRenderer_250
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
