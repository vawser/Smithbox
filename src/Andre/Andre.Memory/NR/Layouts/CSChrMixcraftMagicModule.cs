using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrMixcraftMagicModule</summary>
[GameClass("CS::CSChrMixcraftMagicModule", Vtable = 0x2C13448, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSChrMixcraftMagicModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
