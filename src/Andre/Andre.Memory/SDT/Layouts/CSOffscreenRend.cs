using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSOffscreenRend. Pictures of scenes that are drawn apart from the main one, such as models in menus</summary>
[GameClass("NS_SPRJ::CSOffscreenRend", Vtable = 0x2B6B970, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSOffscreenRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x8)]
    [Source("FC6ED0 makes the page OFFSCREEN REND; FC0A60 adds each picture to it")]
    public FD4DebugMenuItem* DebugMenu;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
