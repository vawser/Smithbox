using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrBehaviorDataModule</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorDataModule", Vtable = 0x2892328, Size = 0x310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x310)]
public unsafe struct SprjChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x160)]
    public ulong Unk_160;
}
