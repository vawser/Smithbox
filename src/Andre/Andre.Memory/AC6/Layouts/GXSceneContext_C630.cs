using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXSceneContext points to at 0xC630. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+C630")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXSceneContext_C630
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
