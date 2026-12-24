using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xC0B0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+C0B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct GXSceneContext_C0B0
{
    [FieldOffset(0xE0)]
    public nint Unk_E0;

    [FieldOffset(0x100)]
    public ulong Unk_100;
}
