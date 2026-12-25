using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkCondition. One condition an event waits for; each kind has a class of its own with its values from +28.</summary>
[GameClass("CS::CSEmkCondition", Vtable = 0x2A5FE80, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEmkCondition
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Next condition of the same group.</summary>
    [FieldOffset(0x8)]
    [Source("582E80")]
    public CSEmkCondition* NextInGroup;

    /// <summary>Next condition of the event, whatever its group.</summary>
    [FieldOffset(0x10)]
    [Source("583210")]
    public CSEmkCondition* NextInEvent;

    /// <summary>Bit 0: IsMet. The condition was met at the last check (582FE0 reads it to decide about the group)</summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsMet => (Flags_18 >> 0 & 1) != 0;

    [FieldOffset(0x19)]
    [Source("582E80 copies the ID of the group here")]
    public sbyte GroupId;

    /// <summary>Index of the instruction that made the condition.</summary>
    [FieldOffset(0x1C)]
    [Source("584B20 stores what the event's function 583E20 returns")]
    public int InstructionIndex;

    /// <summary>
    /// Bit 0: IsForced. The result is set by hand, for debugging (582FE0 then takes IsForcedMet instead of IsMet)<br/>
    /// Bit 1: IsForcedMet. Result to use while IsForced is set (582FE0)<br/>
    /// </summary>
    [FieldOffset(0x20)]
    public byte Flags_20;
    public readonly bool IsForced => (Flags_20 >> 0 & 1) != 0;
    public readonly bool IsForcedMet => (Flags_20 >> 1 & 1) != 0;
}
