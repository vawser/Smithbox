using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventBloodStainCtrl</summary>
[GameClass("NS_SPRJ::SprjEventBloodStainCtrl", Vtable = 0x2991678, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventBloodStainCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object that shows the bloodstain of the player, null for none.</summary>
    [FieldOffset(0x8)]
    [Source("6D7360 returns it, 6D7550 stores it; only the network test step (A78F10, A7A080) calls that")]
    public nint PlayerBloodStain;

    [FieldOffset(0x10)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}
