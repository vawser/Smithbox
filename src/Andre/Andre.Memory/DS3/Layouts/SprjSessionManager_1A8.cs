using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjSessionManagerImp points to at 0x1A8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjSessionManagerImp+1A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjSessionManager_1A8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
