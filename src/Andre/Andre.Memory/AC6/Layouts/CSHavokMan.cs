using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHavokManImp. Owns the Havok physics world, its threads and its collision rules</summary>
[GameClass("CS::CSHavokManImp", Vtable = 0x3AC2FA8, Size = 0x228)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct CSHavokMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Havok's memory router of the main thread, through which it gets its memory</summary>
    [FieldOffset(0x8)]
    [Source("inferred: returned by the start-up call of CS::CSFreeListMemorySystem and handed on with an error callback to Havok's base start-up")]
    public nint MemoryRouter;

    /// <summary>Havok set-up that each game thread gets</summary>
    [FieldOffset(0x10)]
    [Source("the constructor 1465600 creates it with 146A930")]
    public CSHkThreadLocalProcess* ThreadLocalProcess;

    /// <summary>Havok's visual debugger, null when it is off</summary>
    [FieldOffset(0x18)]
    [Source("1466FF0 adds the process context at +98 to it; only made with the setting \"Havok.Debugger\"")]
    public nint VisualDebugger;

    /// <summary>Runs Havok's physics and animation tasks on the worker threads</summary>
    [FieldOffset(0x20)]
    [Source("1467310 creates it with the thread count; 3AEBC0 starts it with the thread pool; 3AE7F0 gives it the animation tasks")]
    public nint TaskScheduler;

    /// <summary>
    /// Queue of physics tasks<br/>
    /// Points to a hkDefaultTaskQueue<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("class created in 1467310")]
    public nint TaskQueue;

    /// <summary>Worker threads for physics</summary>
    [FieldOffset(0x30)]
    [Source("class created in 1467310")]
    public nint ThreadPool;

    /// <summary>Pointer to the way tasks run: 0 on one thread, 1 task queue, 2 task scheduler</summary>
    [FieldOffset(0x38)]
    [Source("points at the int that 146A7F0 and 1467310 test")]
    public nint ThreadMode;

    /// <summary>Number of threads that run physics</summary>
    [FieldOffset(0x40)]
    [Source("thread pool is created with one less, for the calling thread")]
    public sbyte ThreadCount;

    /// <summary>Whether Havok's visual debugger is started</summary>
    [FieldOffset(0x41)]
    [Source("the constructor reads the setting \"Havok.Debugger\" into it")]
    public bool IsDebuggerEnabled;

    /// <summary>Whether Havok's timers are recorded for each thread</summary>
    [FieldOffset(0x42)]
    [Source("when set, each thread gets a 2,000,000-byte timer buffer")]
    public bool UseThreadTimers;

    /// <summary>Not named yet. Seen: points to an object: reads its +38 (Int32); points to an object: reads its +30 (UInt64); passed as rcx to 2921E60.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>
    /// Memory for the streams of a physics step<br/>
    /// Points to a hkDynamicBlockStreamAllocator<br/>
    /// </summary>
    [FieldOffset(0x68)]
    [Source("the constructor 1465600 creates it; 1467BD0 passes it on with the world")]
    public nint StreamAllocator;

    /// <summary>Memory for the bodies, motions and constraints of the physics world</summary>
    [FieldOffset(0x70)]
    [Source("14674E0 creates it with 14865A0; 1467BD0 and 1466DD0 use it")]
    public CSHavokBufferCapacity* BufferCapacity;

    /// <summary>Physics world of the game</summary>
    [FieldOffset(0x78)]
    [Source("1467BD0 clears it; 14BC320 and 14BDE90 take the world from it")]
    public CSPhysWorld* PhysWorld;

    /// <summary>
    /// Decides which bodies collide<br/>
    /// Points to a hknpConstraintCollisionFilter<br/>
    /// </summary>
    [FieldOffset(0x88)]
    [Source("class created in 1467260")]
    public nint CollisionFilter;

    /// <summary>The game's own collision rules, used by physics queries and, through CollisionFilter, by the bodies</summary>
    [FieldOffset(0x90)]
    [Source("class created by 147EE80; 1467260 also puts it inside CollisionFilter; ray and shape casts such as 8C2DC0 get it")]
    public CSCollisionFilter* GameCollisionFilter;

    /// <summary>
    /// Context of Havok's visual debugger<br/>
    /// Points to a hknpProcessContext<br/>
    /// </summary>
    [FieldOffset(0x98)]
    [Source("1466FF0 creates it with the debugger and adds it to +18")]
    public nint VisualDebuggerContext;

    /// <summary>Task graph for moving character proxies</summary>
    [FieldOffset(0xA0)]
    [Source("1466980 hands it to 59FFFE5 with the list at +A8")]
    public nint ProxyTaskGraph;

    /// <summary>Character proxies to move in this step</summary>
    [FieldOffset(0xA8)]
    [Source("hkArray of 30h-byte entries; 1466AF0 adds a proxy without an extra object, 1466980 runs them with the graph at +A0")]
    public nint ProxyRequests;

    /// <summary>Number of character proxies to move</summary>
    [FieldOffset(0xB0)]
    [Source("count of that hkArray (1466AF0)")]
    public int ProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xB4)]
    [Source("capacity of that hkArray (1466AF0)")]
    public uint ProxyRequestCapacity;

    /// <summary>Proxies whose bodies are put at their new place before the next move</summary>
    [FieldOffset(0xB8)]
    [Source("hkArray of 20h-byte entries that 1466AF0 adds next to +A8; 1466980 puts the body of each proxy (2101E00) at its place and empties the list")]
    public nint MovedProxies;

    /// <summary>Number of proxies in the list</summary>
    [FieldOffset(0xC0)]
    [Source("count of that hkArray; 1466980 sets it to 0")]
    public int MovedProxyCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xC4)]
    [Source("capacity of that hkArray (1466AF0)")]
    public uint MovedProxyCapacity;

    /// <summary>Task graph for the proxies that bring an extra object</summary>
    [FieldOffset(0xC8)]
    [Source("1466980 passes it on with the list at +D0")]
    public nint LinkedProxyTaskGraph;

    /// <summary>Proxies with an extra object to move in this step</summary>
    [FieldOffset(0xD0)]
    [Source("1466AF0 adds 30h bytes for a proxy that brings an extra object; 1466980 runs them with the graph at +C8, 14668C0 works on the results")]
    public nint LinkedProxyRequests;

    /// <summary>Number of proxies with an extra object</summary>
    [FieldOffset(0xD8)]
    [Source("size of that hkArray")]
    public int LinkedProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xDC)]
    [Source("capacity of that hkArray")]
    public uint LinkedProxyRequestCapacity;

    /// <summary>The same list for the proxies with an extra object</summary>
    [FieldOffset(0xE0)]
    [Source("hkArray of 20h-byte entries that 1466AF0 adds next to +D0; 1466980 handles it like +B8")]
    public nint MovedLinkedProxies;

    /// <summary>Number of proxies in the list</summary>
    [FieldOffset(0xE8)]
    [Source("count of that hkArray; 1466980 sets it to 0")]
    public int MovedLinkedProxyCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xEC)]
    [Source("capacity of that hkArray (1466AF0)")]
    public uint MovedLinkedProxyCapacity;

    /// <summary>Extra object of each of these proxies</summary>
    [FieldOffset(0xF0)]
    [Source("hkArray of pointers that 1466AF0 fills together with +D0")]
    public nint LinkedProxyObjects;

    /// <summary>Number of extra objects</summary>
    [FieldOffset(0xF8)]
    [Source("count of that hkArray; 1466980 sets it to 0")]
    public int LinkedProxyObjectCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xFC)]
    [Source("capacity of that hkArray (1466AF0)")]
    public uint LinkedProxyObjectCapacity;

    [FieldOffset(0x100)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x128)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_128;

    [FieldOffset(0x150)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_150;

    [FieldOffset(0x178)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_178;

    [FieldOffset(0x1A0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1A0;

    [FieldOffset(0x1C8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1C8;

    [FieldOffset(0x1F0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1F0;
}
