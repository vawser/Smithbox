using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>Scaleform::Log. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Scaleform::Log", Vtable = 0x2B9FC38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct Log
{
    [FieldOffset(0x0)]
    public RefCountBase_Log_2 Base;
}
