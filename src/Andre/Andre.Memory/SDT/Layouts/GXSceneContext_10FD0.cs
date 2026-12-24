using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXSceneContext points to at 0x10FD0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+10FD0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct GXSceneContext_10FD0
{
    [FieldOffset(0xA0)]
    public nint Unk_A0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
