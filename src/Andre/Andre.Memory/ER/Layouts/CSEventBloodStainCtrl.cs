using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventBloodStainCtrl</summary>
[GameClass("CS::CSEventBloodStainCtrl", Vtable = 0x2A76AB0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEventBloodStainCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The bloodstain object of the player, null for none.</summary>
    [FieldOffset(0x8)]
    [Source("setter 5FD3A0, getter 5FCF30; 5FCF40 resets the object but keeps the pointer")]
    public nint PlayerBloodStain;
}
