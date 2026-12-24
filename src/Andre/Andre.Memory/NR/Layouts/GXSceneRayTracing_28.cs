using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXSceneContext+C530 points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+C530+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXSceneRayTracing_28
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
