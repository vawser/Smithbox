using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaTalkBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaTalkBase", Vtable = 0x2CDEE98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSWorldAreaTalkBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
