using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDlcPlatformImp_forSteam</summary>
[GameClass("CS::CSDlcPlatformImp_forSteam", Vtable = 0x2BDDC30, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSDlcPlatformImp_forSteam
{
    [FieldOffset(0x0)] public CSDlcPlatformImp Base;
    [FieldOffset(0x108)] public CCallbackImpl_4 CCallbackImpl_4;
}
