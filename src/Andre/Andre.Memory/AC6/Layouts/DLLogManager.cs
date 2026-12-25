using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLG::DLLogManagerImpl. Its size isn't known: the struct ends at the last field found. Manager of the log messages of the engine</summary>
[GameClass("DLLG::DLLogManagerImpl", Vtable = 0x4047FB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA20)]
public unsafe struct DLLogManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How messages are written; the object runs in the background (DLBackgroundStrategy)</summary>
    [FieldOffset(0x8)]
    [Source("297D4E0 stops and frees it at the end; 297DDB0 asks for its class")]
    public nint Strategy;

    /// <summary>The tree of log categories</summary>
    [FieldOffset(0x10)]
    [Source("297D4E0 closes and frees it; 297DDB0 asks for its class")]
    public DLHierarchy* Hierarchy;

    /// <summary>Allocator used for the messages</summary>
    [FieldOffset(0x18)]
    [Source("297CE50 stores the own heap at B8 here, or BaseAllocator when no heap is wanted")]
    public nint MessageAllocator;

    /// <summary>Allocator the heaps of the manager are made from</summary>
    [FieldOffset(0x20)]
    [Source("297CE50 stores the allocator from the settings, or the default one")]
    public nint BaseAllocator;

    /// <summary>Size of the own heap, in bytes</summary>
    [FieldOffset(0x28)]
    [Source("297CE50 takes it from the settings, 20000h without; the heap at A0 is made with it, none at 0")]
    public uint HeapSize;

    /// <summary>Size of the second heap, in bytes</summary>
    [FieldOffset(0x2C)]
    [Source("297CE50 stores at least 10400h and makes the second heap at 540 with it")]
    public uint BufferHeapSize;

    /// <summary>Not named yet. Seen: set to the result of virtual 18 of DLLG::Strategy::DLBackgroundStrategy; passed as rdx to virtual 18 of DLLG::Strategy::DLBackgroundStrategy; set to 0.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    /// <summary>Lock of the state bits</summary>
    [FieldOffset(0x38)]
    [Source("297D4E0, 297CE50 and 297DDB0 take it around the bits at 98")]
    public DLPlainLightMutex StateLock;

    /// <summary>Lock held while the manager is set up or closed</summary>
    [FieldOffset(0x68)]
    [Source("297CE50 and 297D4E0 hold it while the manager is set up or closed")]
    public DLPlainLightMutex SetupLock;

    /// <summary>
    /// Bit 0: IsInitialized. True once the manager is set up (297CE50 does nothing when it is set (mask 01), 297D4E0 clears it)<br/>
    /// Bit 1: IsClosing. True while the manager is being closed (297D4E0 sets it (mask 02) at its start and clears it at its end; 297DDB0 refuses work while it is set)<br/>
    /// </summary>
    [FieldOffset(0x98)]
    public byte Flags_98;
    public readonly bool IsInitialized => (Flags_98 >> 0 & 1) != 0;
    public readonly bool IsClosing => (Flags_98 >> 1 & 1) != 0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2BD9A0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2BD9A0.</summary>
    [FieldOffset(0x540)]
    public ulong Unk_540;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x550)]
    public ulong Unk_550;

    /// <summary>Not named yet. Seen: returned by 297DDB0 virtual DLLG::DLLogManagerImpl[38]; tested for 0; set to 0.</summary>
    [FieldOffset(0x9E0)]
    public ulong Unk_9E0;

    [FieldOffset(0x9E8)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0xA18)]
    public nint DLAllocator;
}
