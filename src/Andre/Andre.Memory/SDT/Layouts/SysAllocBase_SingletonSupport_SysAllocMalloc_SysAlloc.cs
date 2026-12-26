using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>Scaleform::SysAllocBase_SingletonSupport&lt;Scaleform::SysAllocMalloc,Scaleform::SysAlloc&gt;</summary>
[GameClass("Scaleform::SysAllocBase_SingletonSupport<Scaleform::SysAllocMalloc,Scaleform::SysAlloc>", Vtable = 0x29729A8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SysAllocBase_SingletonSupport_SysAllocMalloc_SysAlloc
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
