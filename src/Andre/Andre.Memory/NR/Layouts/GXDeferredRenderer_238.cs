using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem+DA50 points to at 0x238. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+DA50+238")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GXDeferredRenderer_238
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
