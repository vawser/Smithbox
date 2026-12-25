using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformLog. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSScaleformLog", Vtable = 0x2BBECA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSScaleformLog
{
    [FieldOffset(0x0)]
    public Log Base;
}
