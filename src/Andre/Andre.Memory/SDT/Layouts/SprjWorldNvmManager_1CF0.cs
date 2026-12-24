using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldNvmManagerImp points to at 0x1CF0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp+1CF0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct SprjWorldNvmManager_1CF0
{
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;
}
