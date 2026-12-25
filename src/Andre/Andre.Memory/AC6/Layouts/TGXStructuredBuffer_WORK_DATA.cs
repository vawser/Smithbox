using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::WORK_DATA&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::TGXStructuredBuffer<GXSR::GXLightingSystem::WORK_DATA>")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct TGXStructuredBuffer_WORK_DATA
{
    /// <summary>Not named yet. Seen: passed as rcx to 28F62C0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as r8 to 28F4E10; address passed as rdx to 262EB90; passed as r8 to 28F4DF0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
