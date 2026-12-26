using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLLogManagerImpl. Its size isn't known: the struct ends at the last field found. Manager of the log messages of the engine</summary>
[GameClass("DLLG::DLLogManagerImpl", Vtable = 0x2DD3AB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA20)]
public unsafe struct DLLogManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How messages are written; the object runs in the background (DLBackgroundStrategy)</summary>
    [FieldOffset(0x8)]
    [Source("1A34990 stops and frees it at the end; 1A35260 asks for its class")]
    public nint Strategy;

    /// <summary>The tree of log categories</summary>
    [FieldOffset(0x10)]
    [Source("1A34990 closes and frees it; 1A35260 asks for its class")]
    public DLHierarchy* Hierarchy;

    /// <summary>Allocator used for the messages</summary>
    [FieldOffset(0x18)]
    [Source("1A34300 stores the own heap at B8 here, or BaseAllocator when no heap is wanted")]
    public nint MessageAllocator;

    /// <summary>Allocator the heaps of the manager are made from</summary>
    [FieldOffset(0x20)]
    [Source("1A34300 stores the allocator from the settings, or the default one")]
    public nint BaseAllocator;

    /// <summary>Size of the own heap, in bytes</summary>
    [FieldOffset(0x28)]
    [Source("1A34300 takes it from the settings, 20000h without; the heap at A0 is made with it, none at 0")]
    public uint HeapSize;

    /// <summary>Size of the second heap, in bytes</summary>
    [FieldOffset(0x2C)]
    [Source("1A34300 stores at least 10400h and makes the second heap at 540 with it")]
    public uint BufferHeapSize;

    /// <summary>Size of the message queue asked from the strategy</summary>
    [FieldOffset(0x30)]
    [Source("inferred: 1A34300 takes it from the settings, at least 40h, and replaces it by what the strategy answers (virtual 18)")]
    public byte MessageLimit;

    /// <summary>Lock of the state bits</summary>
    [FieldOffset(0x38)]
    [Source("1A34990, 1A34300 and 1A35260 take it around the bits at 98")]
    public DLPlainLightMutex StateLock;

    /// <summary>Lock held while the manager is set up or closed</summary>
    [FieldOffset(0x68)]
    [Source("1A34300 and 1A34990 hold it while the manager is set up or closed")]
    public DLPlainLightMutex SetupLock;

    /// <summary>
    /// Bit 0: IsInitialized. True once the manager is set up (1A34300 does nothing when it is set (mask 01), 1A34990 clears it)<br/>
    /// Bit 1: IsClosing. True while the manager is being closed (1A34990 sets it (mask 02) at its start and clears it at its end; 1A35260 refuses work while it is set)<br/>
    /// </summary>
    [FieldOffset(0x98)]
    public byte Flags_98;
    public readonly bool IsInitialized => (Flags_98 >> 0 & 1) != 0;
    public readonly bool IsClosing => (Flags_98 >> 1 & 1) != 0;

    /// <summary>Allocator the memory of the own heap comes from</summary>
    [FieldOffset(0xA0)]
    [Source("1A34990 frees the memory at HeapMemory through it")]
    public nint HeapParentAllocator;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Memory of the own heap</summary>
    [FieldOffset(0xB0)]
    [Source("1A34990 frees it with HeapParentAllocator")]
    public nint HeapMemory;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint DLNonCopyable;

    /// <summary>Allocator the memory of the second heap comes from</summary>
    [FieldOffset(0x540)]
    [Source("1A34990 frees the memory at BufferHeapMemory through it")]
    public nint BufferHeapParentAllocator;

    /// <summary>Memory of the second heap</summary>
    [FieldOffset(0x550)]
    [Source("1A34990 frees it with BufferHeapParentAllocator")]
    public nint BufferHeapMemory;

    /// <summary>Allocator for the message buffers that the game supplied</summary>
    [FieldOffset(0x9E0)]
    [Source("1A34300 copies it from the settings; 1A35260 returns it")]
    public nint GivenBufferAllocator;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x9E8)]
    public nint DLNonCopyable_9E8;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0xA18)]
    public nint DLAllocator;
}
