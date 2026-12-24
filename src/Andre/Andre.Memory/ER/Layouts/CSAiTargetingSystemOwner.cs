using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiTargetingSystemOwner. Its size isn't known: the struct ends at the last field found. What the targeting system sees of its AI and character.</summary>
[GameClass("CS::CSAiTargetingSystemOwner", Vtable = 0x2A20550)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSAiTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 345550")]
    public CSAiThink* AiThink;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
