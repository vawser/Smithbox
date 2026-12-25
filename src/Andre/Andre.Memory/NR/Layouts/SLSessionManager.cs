using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>SaveLoad2::SLSessionManager</summary>
[GameClass("SaveLoad2::SLSessionManager", Vtable = 0x326B458, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SLSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 25A5600.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with a calculation with SaveLoad2::SLSessionManager+30; used in add with SaveLoad2::SLSessionManager+30; and 1.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: compared with 0; sub 1; add SaveLoad2::SLSessionManager+28.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: passed as rdx to 25A63B0; set to 0.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x3C)]
    public byte Unk_3C;

    [FieldOffset(0x40)]
    public DLThread* DLThread;

    /// <summary>Points to a SaveLoad2::SLSessionRunnable</summary>
    [FieldOffset(0x48)]
    public nint SLSessionRunnable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLNonCopyable;
}
