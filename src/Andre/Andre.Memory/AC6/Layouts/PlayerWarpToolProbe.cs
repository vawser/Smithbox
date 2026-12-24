using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>PlayerWarpToolProbe. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("PlayerWarpToolProbe")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PlayerWarpToolProbe
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
