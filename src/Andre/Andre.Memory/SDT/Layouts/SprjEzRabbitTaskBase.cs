using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzRabbitTaskBase</summary>
[GameClass("NS_SPRJ::SprjEzRabbitTaskBase", Vtable = 0x2BD83F8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEzRabbitTaskBase
{
    [FieldOffset(0x0)]
    public SprjEzTask Base;
}
