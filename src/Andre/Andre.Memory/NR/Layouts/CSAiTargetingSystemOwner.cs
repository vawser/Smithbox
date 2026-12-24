using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSAiTargetingSystemOwner. Its size isn't known: the struct ends at the last field found. What the targeting system sees of its AI and character.</summary>
[GameClass("CS::CSAiTargetingSystemOwner", Vtable = 0x2C05050)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSAiTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 2FEBD0")]
    public nint AiThink;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
