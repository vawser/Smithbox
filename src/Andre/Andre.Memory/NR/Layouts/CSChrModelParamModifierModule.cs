using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelParamModifierModule</summary>
[GameClass("CS::CSChrModelParamModifierModule", Vtable = 0x2C11230, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSChrModelParamModifierModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x41)]
    public byte Unk_41;
}
