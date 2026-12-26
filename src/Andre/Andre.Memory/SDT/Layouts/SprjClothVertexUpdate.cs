using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjClothVertexUpdate. Moves the vertices of cloth models, at once, in own threads or in a chosen step</summary>
[GameClass("NS_SPRJ::SprjClothVertexUpdate", Vtable = 0x2B819D8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct SprjClothVertexUpdate
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How the vertices are moved: 0 at once, 1 later in the calling thread, 2 in the threads, started when the result is needed, 3 in the threads, started ahead</summary>
    [FieldOffset(0x8)]
    [Source("1049C00 updates at once at 0 and queues otherwise; 1049D80 works the queue off itself at 1 and through the threads at 2, 1049C90 starts the threads at 3; set to 3")]
    public int Mode;

    /// <summary>Allocator of the queue</summary>
    [FieldOffset(0x10)]
    [Source("constructor 10494D0; 1049A10 frees a node through it")]
    public nint QueueAllocator;

    /// <summary>Head node of the queue of models to update</summary>
    [FieldOffset(0x18)]
    [Source("1049AC0 adds a model in front of it, 1049A10 takes the first from behind it")]
    public nint QueueHead;

    /// <summary>Number of models in the queue</summary>
    [FieldOffset(0x20)]
    [Source("1049AC0 raises it, 1049A10 lowers it")]
    public ulong QueueCount;

    [FieldOffset(0x28)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Allocator of the list of threads</summary>
    [FieldOffset(0x58)]
    [Source("constructor 10494D0")]
    public nint ThreadsAllocator;

    /// <summary>Head node of the list of update threads</summary>
    [FieldOffset(0x60)]
    [Source("constructor 10494D0 adds the SprjClothVertexUpdateThread it makes; 1049C90 walks it to start them and wait for them")]
    public nint ThreadsHead;

    /// <summary>Number of update threads</summary>
    [FieldOffset(0x68)]
    [Source("constructor 10494D0 raises it for each thread")]
    public ulong ThreadCount;
}
