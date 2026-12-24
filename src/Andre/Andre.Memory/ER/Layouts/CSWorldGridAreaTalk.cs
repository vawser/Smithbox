using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGridAreaTalk. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldGridAreaTalk", Vtable = 0x2C060B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSWorldGridAreaTalk
{
    [FieldOffset(0x0)]
    public CSWorldAreaTalkBase Base;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
