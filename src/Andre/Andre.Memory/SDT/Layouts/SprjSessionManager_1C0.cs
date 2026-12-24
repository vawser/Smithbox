using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjSessionManagerImp points to at 0x1C0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjSessionManagerImp+1C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjSessionManager_1C0
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
