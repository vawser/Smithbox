using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlacementDebugManagerImpl</summary>
[GameClass("CS::CSPlacementDebugManagerImpl", Vtable = 0x2A58E28, Size = 0x1468)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1468)]
public unsafe struct CSPlacementDebugManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x1450)]
    public ulong Unk_1450;
}
