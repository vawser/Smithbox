using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAutoHomingModule</summary>
[GameClass("CS::CSChrAutoHomingModule", Vtable = 0x2A34A60, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSChrAutoHomingModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
