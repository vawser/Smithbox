using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHavokManImp</summary>
[GameClass("CS::CSHavokManImp", Vtable = 0x2C9DBA0, Size = 0x218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct CSHavokMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Havok's memory router of the main thread, through which it gets its memory</summary>
    [FieldOffset(0x8)]
    [Source("inferred: returned by the start-up call of CS::CSFreeListMemorySystem and handed on with an error callback to Havok's base start-up")]
    public nint MemoryRouter;

    /// <summary>Not named yet. Seen: passed as rdx to FEC440; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to DB1CA0; passed as rdx to CB532E.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Runs Havok's physics and animation tasks on the worker threads</summary>
    [FieldOffset(0x20)]
    [Source("D8B246 stores it; 17F6D0 starts it together with the thread pool, 17F3A0 gives it the graph of animation tasks")]
    public nint TaskScheduler;

    /// <summary>
    /// Queue of physics tasks<br/>
    /// Points to a hkDefaultTaskQueue<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("class created in D8B0B0; D8ACE5 gives it to the process context")]
    public nint TaskQueue;

    /// <summary>Worker threads for physics</summary>
    [FieldOffset(0x30)]
    [Source("class created in D8B0B0")]
    public nint ThreadPool;

    /// <summary>Pointer to the way tasks run: 0 on one thread, 1 task queue, 2 task scheduler</summary>
    [FieldOffset(0x38)]
    [Source("D91C50 reads and writes the int it points at")]
    public nint ThreadMode;

    /// <summary>Number of threads that run physics</summary>
    [FieldOffset(0x40)]
    [Source("thread pool is created with one less, for the calling thread")]
    public sbyte ThreadCount;

    /// <summary>Whether Havok's timers are recorded for each thread</summary>
    [FieldOffset(0x42)]
    [Source("when set, each thread gets a 2,000,000-byte timer buffer")]
    public bool UseThreadTimers;

    /// <summary>Not named yet. Seen: passed as rcx to D90EA0; passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLNonCopyable;

    /// <summary>
    /// Memory for the streams of a physics step<br/>
    /// Points to a hkDynamicBlockStreamAllocator<br/>
    /// </summary>
    [FieldOffset(0x88)]
    [Source("class created in D8B400")]
    public nint StreamAllocator;

    /// <summary>Memory for the bodies, motions and constraints of the physics world</summary>
    [FieldOffset(0x90)]
    [Source("D8B400 creates it before the physics world and gives it the world")]
    public CSHavokBufferCapacity* BufferCapacity;

    /// <summary>Physics world of the game</summary>
    [FieldOffset(0x98)]
    [Source("D8B400 creates it; used by nearly all ray and shape casts")]
    public CSPhysWorld* PhysWorld;

    /// <summary>
    /// Decides which bodies collide<br/>
    /// Points to a hknpConstraintCollisionFilter<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("D8ABB0 creates it (1A45A10), puts +C0 inside it and gives it to the world")]
    public nint CollisionFilter;

    /// <summary>The game's own collision rules, used by physics queries and, through CollisionFilter, by the bodies</summary>
    [FieldOffset(0xC0)]
    [Source("D8AC2E stores it; D8AC57 also puts it inside CollisionFilter")]
    public CSCollisionFilter* GameCollisionFilter;

    /// <summary>
    /// Context of Havok's visual debugger<br/>
    /// Points to a hknpProcessContext<br/>
    /// </summary>
    [FieldOffset(0xC8)]
    [Source("class created in D8ABB0 with the debugger's setup")]
    public nint VisualDebuggerContext;

    /// <summary>Task graph for moving character proxies</summary>
    [FieldOffset(0xD0)]
    [Source("D8A600 runs it with the list at +D8")]
    public nint ProxyTaskGraph;

    /// <summary>Character proxies to move in this step</summary>
    [FieldOffset(0xD8)]
    [Source("hkArray of 30h-byte entries added by D8A6E0")]
    public nint ProxyRequests;

    /// <summary>Number of character proxies to move</summary>
    [FieldOffset(0xE0)]
    [Source("size of that hkArray")]
    public int ProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xE4)]
    [Source("capacity of the hkArray at +D8 (D8A6E0)")]
    public uint ProxyRequestCapacity;

    /// <summary>Task graph for the proxies that bring an extra object</summary>
    [FieldOffset(0xE8)]
    [Source("D8A600 runs it with the list at +F0")]
    public nint LinkedProxyTaskGraph;

    /// <summary>Proxies with an extra object to move in this step</summary>
    [FieldOffset(0xF0)]
    [Source("hkArray of 30h-byte entries added by D8A6E0")]
    public nint LinkedProxyRequests;

    /// <summary>Number of proxies with an extra object</summary>
    [FieldOffset(0xF8)]
    [Source("size of that hkArray")]
    public int LinkedProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xFC)]
    [Source("capacity of the hkArray at +F0 (D8A6E0)")]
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

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; passed as rcx to 40BEF3; tested for 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Largest contact impulse of assets and of ragdoll bodies that follow the animation (keyframed)</summary>
    [FieldOffset(0x208)]
    [Source("1CF0D0 gives it to asset bodies, DB5C80 and DB5E10 to ragdoll bodies; the constructor sets 5")]
    public float MaxContactImpulse;

    /// <summary>Largest contact impulse of ragdoll bodies that move freely</summary>
    [FieldOffset(0x20C)]
    [Source("DB5E10 uses it instead of +208; the constructor sets 6280")]
    public float DynamicMaxContactImpulse;

    /// <summary>Whether ragdoll bodies get the impulse limits</summary>
    [FieldOffset(0x210)]
    [Source("DB5C80 and DB5E10 set the limits only when it is on")]
    public bool LimitRagdollContactImpulse;

    /// <summary>Whether ragdoll bodies added to the physics world are also given to the cloth</summary>
    [FieldOffset(0x212)]
    [Source("inferred: DB4880 hands the bodies it adds to the world to the cloth manager (D84710) only when it is set")]
    public bool AddRagdollsToCloth;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x213)]
    public byte Unk_213;
}
