using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::DEBUG_INFO&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::TGXStructuredBuffer<GXSR::GXLightingSystem::DEBUG_INFO>")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct TGXStructuredBuffer_DEBUG_INFO
{
    /// <summary>Not named yet. Seen: passed as rcx to 28F62C0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
