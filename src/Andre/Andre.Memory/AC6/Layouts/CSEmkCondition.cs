using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEmkCondition. One condition an event waits for; each kind has a class of its own with its values from +28.</summary>
[GameClass("CS::CSEmkCondition", Vtable = 0x38753C8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEmkCondition
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Next condition of the same group.</summary>
    [FieldOffset(0x8)]
    [Source("A96310")]
    public CSEmkCondition* NextInGroup;

    /// <summary>Next condition of the event, whatever its group.</summary>
    [FieldOffset(0x10)]
    [Source("A96970")]
    public CSEmkCondition* NextInEvent;

    /// <summary>Bit 0: IsMet. The condition was met at the last check (A96490 reads it to decide about the group)</summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsMet => (Flags_18 >> 0 & 1) != 0;

    [FieldOffset(0x19)]
    [Source("A96310 copies the ID of the group here")]
    public sbyte GroupId;

    /// <summary>
    /// Bit 0: IsForced. The result is set by hand, for debugging (A96490 takes IsForcedMet in place of IsMet while it is set)<br/>
    /// Bit 1: IsForcedMet. Result to use while IsForced is set (A96490)<br/>
    /// </summary>
    [FieldOffset(0x24)]
    public byte Flags_24;
    public readonly bool IsForced => (Flags_24 >> 0 & 1) != 0;
    public readonly bool IsForcedMet => (Flags_24 >> 1 & 1) != 0;
}
