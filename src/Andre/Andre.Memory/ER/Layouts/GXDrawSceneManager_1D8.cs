using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXBS::GXDrawSceneManager points to at 0x1D8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXBS::GXDrawSceneManager+1D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x25)]
public unsafe struct GXDrawSceneManager_1D8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x24)]
    public byte Unk_24;
}
