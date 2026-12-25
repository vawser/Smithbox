using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLG::DLLogManagerImpl. Its size isn't known: the struct ends at the last field found. Manager of the log messages of the engine</summary>
[GameClass("DLLG::DLLogManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA20)]
public unsafe struct DLLogManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>How messages are written; the object runs in the background (DLBackgroundStrategy)</summary>
    [FieldOffset(0x8)]
    [Source("21B3E00 stops and frees it at the end; 21B4680 asks for its class")]
    public nint Strategy;

    /// <summary>The tree of log categories</summary>
    [FieldOffset(0x10)]
    [Source("21B3E00 closes and frees it; 21B4680 asks for its class")]
    public DLHierarchy* Hierarchy;

    /// <summary>Allocator used for the messages</summary>
    [FieldOffset(0x18)]
    [Source("21B3780 stores the own heap at B8 here, or BaseAllocator when no heap is wanted")]
    public nint MessageAllocator;

    /// <summary>Allocator the heaps of the manager are made from</summary>
    [FieldOffset(0x20)]
    [Source("21B3780 stores the allocator from the settings, or the default one")]
    public nint BaseAllocator;

    /// <summary>Size of the own heap, in bytes</summary>
    [FieldOffset(0x28)]
    [Source("21B3780 takes it from the settings, 20000h without; the heap at A0 is made with it, none at 0")]
    public uint HeapSize;

    /// <summary>Size of the second heap, in bytes</summary>
    [FieldOffset(0x2C)]
    [Source("code after 21B388F stores at least 10400h and makes the second heap at 540 with it")]
    public uint BufferHeapSize;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 18 of DLLG::Strategy::DLBackgroundStrategy; set to 0.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    /// <summary>Lock of the state bits</summary>
    [FieldOffset(0x38)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint StateLock;

    /// <summary>Lock held while the manager is set up or closed</summary>
    [FieldOffset(0x68)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint SetupLock;

    /// <summary>Not named yet. Seen: compared with DLLG::DLLogManagerImpl+98 Flags_98 {0:IsInitialized, 1:IsClosing}.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>
    /// Bit 0: IsInitialized. True once the manager is set up (21B3780 does nothing when it is set (mask 01), 21B3E00 clears it)<br/>
    /// Bit 1: IsClosing. True while the manager is being closed (21B3E00 sets it (mask 02) at its start and clears it at its end; 21B4680 refuses work while it is set)<br/>
    /// </summary>
    [FieldOffset(0x98)]
    public byte Flags_98;
    public readonly bool IsInitialized => (Flags_98 >> 0 & 1) != 0;
    public readonly bool IsClosing => (Flags_98 >> 1 & 1) != 0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 129E80.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 129E80.</summary>
    [FieldOffset(0x540)]
    public ulong Unk_540;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x550)]
    public ulong Unk_550;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x9E0)]
    public ulong Unk_9E0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x9E8)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0xA18)]
    public nint DLAllocator;
}
