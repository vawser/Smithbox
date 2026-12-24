using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrSuperArmorModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrSuperArmorModule", Vtable = 0x2A3FC58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CSChrSuperArmorModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] [Source("state machine 400 SA取得")] public float SuperArmor;
}
