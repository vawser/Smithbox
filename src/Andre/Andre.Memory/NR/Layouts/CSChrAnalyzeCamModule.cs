using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAnalyzeCamModule</summary>
[GameClass("CS::CSChrAnalyzeCamModule", Vtable = 0x2C0C8D8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrAnalyzeCamModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x12)]
    public byte Unk_12;
}
