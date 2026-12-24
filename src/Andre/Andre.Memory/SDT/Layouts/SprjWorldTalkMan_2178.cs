using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldTalkManImpl points to at 0x2178. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjWorldTalkManImpl+2178")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C)]
public unsafe struct SprjWorldTalkMan_2178
{
    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x78)]
    public float Unk_78;
}
