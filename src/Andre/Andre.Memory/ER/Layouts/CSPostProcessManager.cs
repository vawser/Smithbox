using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPostProcessManager</summary>
[GameClass("CS::CSPostProcessManager", Vtable = 0x2B73A18, Size = 0xB60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB60)]
public unsafe struct CSPostProcessManager
{
    [FieldOffset(0x0)]
    public GXPostProcessManager Base;
}
