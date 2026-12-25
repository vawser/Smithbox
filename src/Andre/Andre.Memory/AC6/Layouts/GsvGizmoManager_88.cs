using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What Gsv::GsvGizmoManager points to at 0x88. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("Gsv::GsvGizmoManager+88")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GsvGizmoManager_88
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rcx to 13CDF40.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
