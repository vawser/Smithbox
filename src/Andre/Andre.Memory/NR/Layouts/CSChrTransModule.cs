using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrTransModule</summary>
[GameClass("CS::CSChrTransModule", Vtable = 0x2C15020, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrTransModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;
}
