using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjTargetingSystemBase points to at 0x40. It has no vtable, so the game doesn't tell its name. How far an AI is towards noticing one character near it</summary>
[GameClass("NS_SPRJ::SprjTargetingSystemBase+40", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DetectionGauge
{
    /// <summary>0 to 100; at 100 the AI turns to the place of the character and the gauge starts anew</summary>
    [FieldOffset(0x0)]
    [Source("612400 adds NpcThinkParam.aroundTargetIncrementPoint or IndicationTargetIncrementPoint times the frame time and the SpEffect factor of the character sensed, and takes off 20 a second otherwise; 626430 compares it with 100")]
    public float Value;

    /// <summary>The gauge empties</summary>
    [FieldOffset(0x4)]
    [Source("626430 sets it when the character is no longer sensed; 612400 then lowers Value")]
    public bool IsFalling;

    /// <summary>The character sensed: target accessor object with its class at the start</summary>
    [FieldOffset(0x8)]
    [Source("612310 returns its address, 6126A0 sets it up; 626430 and 612400 look the character sensed up through it")]
    public nint Target;

    /// <summary>Handle of the character whose AI this is, not of the one sensed</summary>
    [FieldOffset(0x20)]
    [Source("626430 stores the handle of the AI's own character here (612170); 612400 looks that character up and compares its place with that of Target")]
    public uint OwnerHandle;
}
