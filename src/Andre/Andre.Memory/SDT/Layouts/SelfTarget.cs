using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiThink::SelfTarget</summary>
[GameClass("NS_SPRJ::SprjAiThink::SelfTarget", Vtable = 0x2960258, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SelfTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
