using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSaveContent</summary>
[GameClass("SaveLoad2::SLSaveContent", Vtable = 0x4199DA8, Size = 0x2F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F8)]
public unsafe struct SLSaveContent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SLContentFormat SLContentFormat;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF51A0.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF51A0.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt64); points to a table of 1-byte steps (UInt8); points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;
}
