using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSMemoryImp points to at 0x38. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::CSMemoryImp+38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSMemoryImp_38
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
