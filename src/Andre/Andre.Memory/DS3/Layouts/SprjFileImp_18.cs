using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjFileImp points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjFileImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct SprjFileImp_18
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
