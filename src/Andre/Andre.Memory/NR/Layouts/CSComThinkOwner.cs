using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSComThinkOwner. Its size isn't known: the struct ends at the last field found. What a CSAiThink sees of its character.</summary>
[GameClass("CS::CSComThinkOwner", Vtable = 0x2BF9860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSComThinkOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 281CE0 stores its argument, 3A3C60 passes the ComManipulator that holds it")]
    public ComManipulator* Manipulator;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
