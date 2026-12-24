using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrAsmModelRes</summary>
[GameClass("CS::ChrAsmModelRes", Vtable = 0x2B376B8, Size = 0x7C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C8)]
public unsafe struct ChrAsmModelRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
