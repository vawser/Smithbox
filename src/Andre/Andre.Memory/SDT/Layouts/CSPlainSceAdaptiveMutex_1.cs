using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSPlainSceAdaptiveMutex<-1>", Vtable = 0x2B4F230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSPlainSceAdaptiveMutex_1
{
    [FieldOffset(0x0)]
    public CSPlainAdaptiveMutexImp_win32 Base;
}
