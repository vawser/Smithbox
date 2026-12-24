using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzRabbitTaskBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzRabbitTaskBase", Vtable = 0x2CDF648)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzRabbitTaskBase
{
    [FieldOffset(0x0)]
    public CSEzTask Base;
}
