using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PersonalScenarioViewModel</summary>
[GameClass("CS::PersonalScenarioViewModel", Vtable = 0x2C49168, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct PersonalScenarioViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: compared with the result of virtual 178 of CS::PlayerIns; set to 0.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to -1.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;
}
