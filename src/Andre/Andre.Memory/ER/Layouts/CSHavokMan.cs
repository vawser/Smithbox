using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHavokManImp</summary>
[GameClass("CS::CSHavokManImp", Vtable = 0x2B955D8, Size = 0x218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct CSHavokMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Havok's memory router of the main thread, through which it gets its memory</summary>
    [FieldOffset(0x8)]
    [Source("inferred: returned by the start-up call of CS::CSFreeListMemorySystem and handed on with an error callback to Havok's base start-up")]
    public nint MemoryRouter;

    [FieldOffset(0x10)]
    public CSHkThreadLocalProcess* HkThreadLocalProcess;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Runs Havok's physics and animation tasks on the worker threads</summary>
    [FieldOffset(0x20)]
    [Source("C519A0 creates it with the thread count; 1B24D0 starts it together with the thread pool, 1B2180 gives it the graph of animation tasks")]
    public nint TaskScheduler;

    /// <summary>
    /// Queue of physics tasks<br/>
    /// Points to a hkDefaultTaskQueue<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("class created in C519A0")]
    public nint TaskQueue;

    /// <summary>
    /// Worker threads for physics<br/>
    /// Points to a CS::CSHkCpuThreadPool<br/>
    /// </summary>
    [FieldOffset(0x30)]
    [Source("class created in C519A0")]
    public nint ThreadPool;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Number of threads that run physics</summary>
    [FieldOffset(0x40)]
    [Source("thread pool is created with one less, for the calling thread")]
    public sbyte ThreadCount;

    /// <summary>Whether Havok's timers are recorded for each thread</summary>
    [FieldOffset(0x42)]
    [Source("when set, each thread gets a 2,000,000-byte timer buffer")]
    public bool UseThreadTimers;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLPlainAdaptiveMutex_1;

    /// <summary>
    /// Memory for the streams of a physics step<br/>
    /// Points to a hkDynamicBlockStreamAllocator<br/>
    /// </summary>
    [FieldOffset(0x88)]
    [Source("class created in C51D10")]
    public nint StreamAllocator;

    [FieldOffset(0x90)]
    public CSHavokBufferCapacity* HavokBufferCapacity;

    [FieldOffset(0x98)]
    public CSPhysWorld* PhysWorld;

    /// <summary>
    /// Decides which bodies collide<br/>
    /// Points to a hknpConstraintCollisionFilter<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("class created in C518D0")]
    public nint CollisionFilter;

    /// <summary>The game's own collision rules, used by physics queries and, through CollisionFilter, by the bodies</summary>
    [FieldOffset(0xC0)]
    [Source("class created by C5F5D0; C518D0 also puts it inside CollisionFilter, and 19 functions pass it to ray and shape casts")]
    public CSCollisionFilter* GameCollisionFilter;

    /// <summary>
    /// Context of Havok's visual debugger<br/>
    /// Points to a hknpProcessContext<br/>
    /// </summary>
    [FieldOffset(0xC8)]
    [Source("class created in C51530 with the debugger's setup")]
    public nint VisualDebuggerContext;

    /// <summary>Task graph for moving character proxies</summary>
    [FieldOffset(0xD0)]
    [Source("first graph that C510C0 runs, test name \"TtChrProxyTest\"")]
    public nint ProxyTaskGraph;

    /// <summary>Character proxies to move in this step</summary>
    [FieldOffset(0xD8)]
    [Source("hkArray of 30h-byte entries added by C511A0")]
    public nint ProxyRequests;

    /// <summary>Number of character proxies to move</summary>
    [FieldOffset(0xE0)]
    [Source("size of that hkArray")]
    public int ProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xE4)]
    [Source("capacity of that hkArray")]
    public uint ProxyRequestCapacity;

    /// <summary>Task graph for the proxies that bring an extra object</summary>
    [FieldOffset(0xE8)]
    [Source("second graph that C510C0 runs")]
    public nint LinkedProxyTaskGraph;

    /// <summary>Proxies with an extra object to move in this step</summary>
    [FieldOffset(0xF0)]
    [Source("hkArray of 30h-byte entries added by C511A0")]
    public nint LinkedProxyRequests;

    /// <summary>Number of proxies with an extra object</summary>
    [FieldOffset(0xF8)]
    [Source("size of that hkArray")]
    public int LinkedProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xFC)]
    [Source("capacity of that hkArray")]
    public uint LinkedProxyRequestCapacity;

    /// <summary>Extra object of each of these proxies</summary>
    [FieldOffset(0x100)]
    [Source("hkArray of pointers filled together with +F0")]
    public nint LinkedProxyObjects;

    /// <summary>Number of extra objects</summary>
    [FieldOffset(0x108)]
    [Source("size of that hkArray")]
    public int LinkedProxyObjectCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0x10C)]
    [Source("capacity of that hkArray")]
    public uint LinkedProxyObjectCapacity;

    [FieldOffset(0x110)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x138)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_138;

    [FieldOffset(0x160)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_160;

    [FieldOffset(0x188)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_188;

    [FieldOffset(0x1B0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1B0;

    [FieldOffset(0x1D8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Largest contact impulse of assets and of ragdoll bodies that follow the animation (keyframed)</summary>
    [FieldOffset(0x208)]
    [Source("written to maxContactImpulse (+40, default float max) of materials in 2308A0 and C7C1B0")]
    public float MaxContactImpulse;

    /// <summary>Largest contact impulse of ragdoll bodies that move freely</summary>
    [FieldOffset(0x20C)]
    [Source("used instead of +208 in C7C1B0 for motion type 2, dynamic")]
    public float DynamicMaxContactImpulse;

    /// <summary>Whether ragdoll bodies get the impulse limits</summary>
    [FieldOffset(0x210)]
    [Source("C7C1B0 and C7C350 set the limits only when it is on")]
    public bool LimitRagdollContactImpulse;

    [FieldOffset(0x212)]
    public byte Unk_212;

    [FieldOffset(0x213)]
    public byte Unk_213;
}
