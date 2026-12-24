using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PersonalScenarioViewModel</summary>
[GameClass("CS::PersonalScenarioViewModel", Vtable = 0x2C49168, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct PersonalScenarioViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
