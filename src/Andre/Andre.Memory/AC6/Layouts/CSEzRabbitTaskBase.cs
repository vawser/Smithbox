using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzRabbitTaskBase</summary>
[GameClass("CS::CSEzRabbitTaskBase", Vtable = 0x3B89E98, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEzRabbitTaskBase
{
    [FieldOffset(0x0)]
    public CSEzTask Base;
}
