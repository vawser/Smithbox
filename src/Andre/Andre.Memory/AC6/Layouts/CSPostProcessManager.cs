using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPostProcessManager</summary>
[GameClass("CS::CSPostProcessManager", Vtable = 0x3A7E330, Size = 0xB80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB80)]
public unsafe struct CSPostProcessManager
{
    [FieldOffset(0x0)]
    public GXPostProcessManager Base;
}
