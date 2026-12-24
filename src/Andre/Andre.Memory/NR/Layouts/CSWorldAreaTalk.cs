using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaTalk. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaTalk", Vtable = 0x2CDEE28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSWorldAreaTalk
{
    [FieldOffset(0x0)]
    public CSWorldAreaTalkBase Base;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
