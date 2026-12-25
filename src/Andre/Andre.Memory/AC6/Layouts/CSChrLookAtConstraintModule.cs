using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrLookAtConstraintModule. Limits for turning parts to a target</summary>
[GameClass("CS::CSChrLookAtConstraintModule", Vtable = 0x381E0A8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrLookAtConstraintModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: returned by 8B0BA0 virtual CS::CSChrLookAtConstraintModule[28].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 8B0BE0 virtual CS::CSChrLookAtConstraintModule[30].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>The limits for the player's parts have been set up.</summary>
    [FieldOffset(0x58)]
    [Source("8B0230 sets the limits up from the player's parts once and then sets it; 8AFF50 clears it")]
    public bool IsPlayerSetUp;
}
