using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkCondition. One condition an event waits for; each kind has a class of its own with its values from +20.</summary>
[GameClass("NS_SPRJ::SprjEmkCondition", Vtable = 0x296CCA0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEmkCondition
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Next condition of the same group.</summary>
    [FieldOffset(0x8)]
    [Source("65C170")]
    public SprjEmkCondition* NextInGroup;

    /// <summary>Bit 0: IsMet. The condition was met at the last check (the check function of each condition (6591B3 and others) stores its result, 65C310 reads it)</summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsMet => (Flags_10 >> 0 & 1) != 0;

    /// <summary>Group the condition belongs to.</summary>
    [FieldOffset(0x11)]
    [Source("65C170 compares and stores it")]
    public sbyte GroupId;

    /// <summary>
    /// Bit 0: IsForced. The result is set by hand, for debugging (65C310 then takes IsForcedMet instead of the check)<br/>
    /// Bit 1: IsForcedMet. Result to use while IsForced is set (65C310)<br/>
    /// </summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsForced => (Flags_18 >> 0 & 1) != 0;
    public readonly bool IsForcedMet => (Flags_18 >> 1 & 1) != 0;
}
