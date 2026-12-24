using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGxResourceRepository</summary>
[GameClass("CS::CSGxResourceRepository", Vtable = 0x2B73D48, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSGxResourceRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public byte Unk_10;
}
