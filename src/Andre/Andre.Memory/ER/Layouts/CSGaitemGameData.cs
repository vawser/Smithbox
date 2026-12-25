using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGaitemGameData</summary>
[GameClass("CS::CSGaitemGameData", Vtable = 0x29E6618, Size = 0x1B598)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B598)]
public unsafe struct CSGaitemGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1B590)]
    public ulong Unk_1B590;
}
