using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXFFX::GXFfxGraphicsResourceManager points to at 0x158. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager+158")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GXFfxGraphicsResourceManager_158
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
