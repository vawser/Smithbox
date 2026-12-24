using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrSfxModule</summary>
[GameClass("CS::CSChrSfxModule", Vtable = 0x2A3F930, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrSfxModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;
}
