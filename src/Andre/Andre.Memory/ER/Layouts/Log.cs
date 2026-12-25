using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Scaleform::Log. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Scaleform::Log", Vtable = 0x2BBEC88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct Log
{
    [FieldOffset(0x0)]
    public RefCountBase_Log_2 Base;
}
