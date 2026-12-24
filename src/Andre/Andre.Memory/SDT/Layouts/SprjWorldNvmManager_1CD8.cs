using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldNvmManagerImp points to at 0x1CD8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp+1CD8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1FC)]
public unsafe struct SprjWorldNvmManager_1CD8
{
    [FieldOffset(0x1F0)] public ulong Unk_1F0;
    [FieldOffset(0x1F8)] public uint Unk_1F8;
}
