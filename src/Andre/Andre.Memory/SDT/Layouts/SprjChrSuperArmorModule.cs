using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrSuperArmorModule. Super armor against flinching</summary>
[GameClass("NS_SPRJ::SprjChrSuperArmorModule", Vtable = 0x2A8D610, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjChrSuperArmorModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The super armor and its recovery.</summary>
    [FieldOffset(0x18)]
    [Source("constructor BDB890; HKS act 3009 ResetSA uses it")]
    public CSSuperArmorDurability Durability;
}
