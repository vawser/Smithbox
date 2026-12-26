using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjRemoMan points to at 0xE0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjRemoMan+E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct SprjRemoMan_E0
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of NS_SPRJ::SprjRemoMan+E0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
