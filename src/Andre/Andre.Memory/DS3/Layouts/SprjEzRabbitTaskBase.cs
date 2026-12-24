using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEzRabbitTaskBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjEzRabbitTaskBase", Vtable = 0x29BA1B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjEzRabbitTaskBase
{
    [FieldOffset(0x0)]
    public SprjEzTask Base;
}
