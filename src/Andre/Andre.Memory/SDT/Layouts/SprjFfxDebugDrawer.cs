using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFfxDebugDrawer</summary>
[GameClass("NS_SPRJ::SprjFfxDebugDrawer", Vtable = 0x2B5E030, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct SprjFfxDebugDrawer
{
    [FieldOffset(0x0)]
    public GXFfxDebugDrawer Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x140)]
    public byte Unk_140;
}
