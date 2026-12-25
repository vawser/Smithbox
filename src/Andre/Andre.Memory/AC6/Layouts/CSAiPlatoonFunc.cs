using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiPlatoonFunc. What the platoon functions of the AI scripts are called with.</summary>
[GameClass("CS::CSAiPlatoonFunc", Vtable = 0x37B3C90, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSAiPlatoonFunc
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The platoon it stands for.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 61E510; AI Lua SetNumber and GetTimer reach the platoon's numbers and timers through it")]
    public nint Platoon;
}
