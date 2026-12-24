using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrVfxModule</summary>
[GameClass("CS::CSChrVfxModule", Vtable = 0x2A411A0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrVfxModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x49)]
    public byte Unk_49;
}
