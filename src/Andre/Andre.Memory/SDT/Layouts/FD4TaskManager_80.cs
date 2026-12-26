using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjTaskImp+8 points to at 0x80. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjTaskImp+8+80")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FD4TaskManager_80
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of NS_SPRJ::SprjTaskImp+8+80.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
