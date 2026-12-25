using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzRabbitTask</summary>
[GameClass("CS::CSEzRabbitTask", Vtable = 0x3B89EC8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEzRabbitTask
{
    [FieldOffset(0x0)]
    public CSEzRabbitTaskBase Base;
}
