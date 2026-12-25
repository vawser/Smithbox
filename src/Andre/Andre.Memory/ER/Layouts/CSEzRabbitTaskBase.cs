using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzRabbitTaskBase</summary>
[GameClass("CS::CSEzRabbitTaskBase", Vtable = 0x2C06B88, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEzRabbitTaskBase
{
    [FieldOffset(0x0)]
    public CSEzTask Base;
}
