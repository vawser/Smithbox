using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp points to at 0x1F70. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+1F70")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjWorldAiManager_1F70
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
