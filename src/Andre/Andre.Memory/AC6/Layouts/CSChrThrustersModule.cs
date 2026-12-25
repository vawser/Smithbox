using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrThrustersModule. Flames of the thrusters</summary>
[GameClass("CS::CSChrThrustersModule", Vtable = 0x38129F8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSChrThrustersModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: returned by 865440 virtual CS::CSChrThrustersModule[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 865480 virtual CS::CSChrThrustersModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>The animation turns the thruster flames off.</summary>
    [FieldOffset(0x50)]
    [Source("time act event 82 sets it (7836A8), 706130 clears it; 865510 puts no thruster effects on while it is set")]
    public bool AreThrustersOff;
}
