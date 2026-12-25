using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTargetingSystem. How the AI of a character finds its targets and how sure it is of them.</summary>
[GameClass("CS::CSTargetingSystem", Vtable = 0x37ACCC0, Size = 0x540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x540)]
public unsafe struct CSTargetingSystem
{
    [FieldOffset(0x0)]
    public CSTargetingSystemBase Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x128)]
    public byte Unk_128;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x190)]
    public nint TargetAccessorBase;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x1E0)]
    public nint TargetAccessorBase_1E0;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x200)]
    public nint TargetAccessorBase_200;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x240)]
    public nint TargetAccessorBase_240;

    [FieldOffset(0x320)]
    public float Unk_320;

    /// <summary>Not named yet. Seen: is an index into a table; used in xor with a calculation with CS::CSTargetingSystem+328; set through B02899 to a calculation with CS::CSTargetingSystem+328, by 6041E12 virtual CS::CSTargetingSystem[30].</summary>
    [FieldOffset(0x328)]
    public uint Unk_328;

    /// <summary>How much the AI knows of its target now, a number from 0 to 8.</summary>
    [FieldOffset(0x334)]
    [Source("AI Lua GetCurrTargetState reads it through 5F8E20")]
    public int TargetState;

    /// <summary>The target state before the last change.</summary>
    [FieldOffset(0x338)]
    [Source("AI Lua GetPrevTargetState reads it; 6091F0 copies TargetState here before it stores a new one")]
    public int PreviousTargetState;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x3B0)]
    public nint TargetAccessorBase_3B0;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x400)]
    public nint TargetAccessorBase_400;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x420)]
    public nint TargetAccessorBase_420;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x460)]
    public nint TargetAccessorBase_460;
}
