using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrBehaviorDataModule</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorDataModule", Vtable = 0x2A76C20, Size = 0x3C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C0)]
public unsafe struct SprjChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x160)]
    public ulong Unk_160;
}
