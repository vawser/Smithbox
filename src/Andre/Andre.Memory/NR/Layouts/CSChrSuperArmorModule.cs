using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrSuperArmorModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrSuperArmorModule", Vtable = 0x2C14430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrSuperArmorModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] [Source("state machine 400 SA取得")] public float SuperArmor;
    [FieldOffset(0x28)] public ulong Unk_28;
}
