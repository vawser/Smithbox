using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrModelParamModifierModule</summary>
[GameClass("CS::CSChrModelParamModifierModule", Vtable = 0x2A3A618, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrModelParamModifierModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
