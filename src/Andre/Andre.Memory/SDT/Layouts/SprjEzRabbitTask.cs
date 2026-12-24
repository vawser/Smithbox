using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzRabbitTask. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjEzRabbitTask", Vtable = 0x2BD8430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjEzRabbitTask
{
    [FieldOffset(0x0)]
    public SprjEzRabbitTaskBase Base;
}
