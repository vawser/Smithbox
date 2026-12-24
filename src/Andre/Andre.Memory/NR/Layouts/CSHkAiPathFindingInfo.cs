using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiPathFindingInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPathFindingInfo", Vtable = 0x2C99AF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSHkAiPathFindingInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
