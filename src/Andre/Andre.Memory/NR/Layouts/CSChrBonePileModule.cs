using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBonePileModule</summary>
[GameClass("CS::CSChrBonePileModule", Vtable = 0x2C10938, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSChrBonePileModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;
}
