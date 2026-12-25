using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrFootInfoModule. Which foot of the character is in front</summary>
[GameClass("CS::CSChrFootInfoModule", Vtable = 0x3806A90, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrFootInfoModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: set to argument rcx; set through 82DAD0 to the result of 2923280, by 8361A0.</summary>
    [FieldOffset(0x10)]
    public CSChrFootInfoModule* Unk_10;

    /// <summary>Number of the left toe's bone; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("82DC70 looks the bone L_Toe up")]
    public int LeftToeBoneIndex;

    /// <summary>Number of the right toe's bone; -1 is none.</summary>
    [FieldOffset(0x1C)]
    [Source("82DC70 looks the bone R_Toe up")]
    public int RightToeBoneIndex;

    /// <summary>The left foot is in front of the right one.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: 82DFA0 compares the third coordinate of the two toes in the model and sets it when the left one's is greater; time act event 610 sets it for the left foot")]
    public bool IsLeftFootForward;

    /// <summary>Foot the animation event says is in front: 0 none, 1 right, 2 left.</summary>
    [FieldOffset(0x21)]
    [Source("time act event 610 sets it to 1 or 2 (82DF20); 82DFA0 stores IsLeftFootForward from it instead and clears it")]
    public byte ForcedFoot;

    /// <summary>The toe bones have to be looked up again.</summary>
    [FieldOffset(0x28)]
    [Source("82DF50 looks the toe bones up with 82DC70 while it is set, then clears it")]
    public bool NeedsBoneLookup;
}
