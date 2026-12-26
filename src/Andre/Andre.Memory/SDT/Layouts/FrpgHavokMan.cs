using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgHavokManImp</summary>
[GameClass("NS_SPRJ::FrpgHavokManImp", Vtable = 0x2A062B0, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct FrpgHavokMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Havok's memory router of the main thread, through which it gets its memory</summary>
    [FieldOffset(0x8)]
    [Source("constructor 939B10 gets it from the memory start-up call and hands it on, with an error callback, to Havok's base start-up")]
    public nint MemoryRouter;

    /// <summary>Prepares each of the game's threads for calling Havok</summary>
    [FieldOffset(0x10)]
    [Source("constructor 939B10 creates it")]
    public CSHkThreadLocalProcess* ThreadLocalProcess;

    /// <summary>Havok's visual debugger. Never created in this game.</summary>
    [FieldOffset(0x18)]
    [Source("93D4B0 steps it by calling 26045E0, 93C0E0 and 93C360 connect and release the physics world; only the constructor 939B10 writes it, with 0")]
    public nint VisualDebugger;

    /// <summary>Runs Havok's physics and animation tasks on the worker threads</summary>
    [FieldOffset(0x20)]
    [Source("104AD60 creates it for 93C760; 653DF0 starts it, 653AA0 gives it the graph of animation tasks")]
    public nint TaskScheduler;

    /// <summary>
    /// Queue the worker threads take Havok's tasks from<br/>
    /// Points to a hkDefaultTaskQueue<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("104AD60 creates it for 93C760; 104ACC0 opens and closes it in mode 1")]
    public nint TaskQueue;

    /// <summary>
    /// Worker threads for Havok<br/>
    /// Points to a hkCpuThreadPool<br/>
    /// </summary>
    [FieldOffset(0x30)]
    [Source("104AD60 creates it for 93C760")]
    public nint ThreadPool;

    /// <summary>What the worker threads are serving: 0 nothing, 1 the task queue, 2 the task scheduler</summary>
    [FieldOffset(0x38)]
    [Source("104ACC0 and 104AFE0 change it: they stop the queue when it was 1 and the scheduler when it was 2; 104A920 clears it")]
    public int ThreadMode;

    /// <summary>Number of threads that run Havok's work</summary>
    [FieldOffset(0x40)]
    [Source("constructor 939B10 takes the number of hardware threads from Havok, at least 1; 93C760 creates the thread pool with one less, for the calling thread")]
    public sbyte ThreadCount;

    /// <summary>Whether Havok's timers are recorded for each thread</summary>
    [FieldOffset(0x42)]
    [Source("setting Havok.DebuggerPerf in constructor 939B10; when set, 93C760 gives each thread a 2,000,000-byte timer buffer")]
    public bool UseThreadTimers;

    /// <summary>Debug: display of the time Havok's work takes. Always null in this game.</summary>
    [FieldOffset(0x48)]
    [Source("93D540 calls 942590, which reads Havok's step timers (\"usecs\"); 93CA90 adds its 128 switches to the debug menu with 942790; only constructor 939B10 and destructor 93A5A0 write it, with 0")]
    public nint TimerDisplay;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>
    /// Memory of fixed size for the data of one step<br/>
    /// Points to a hkFixedBlockStreamAllocator<br/>
    /// </summary>
    [FieldOffset(0x80)]
    [Source("the destructor's type for it; 93D540 hands it to the physics step and 1042480 to the behavior manager")]
    public nint BlockStreamAllocator;

    /// <summary>
    /// Memory of the physics world that grows when needed<br/>
    /// Points to a hkDynamicBlockStreamAllocator<br/>
    /// </summary>
    [FieldOffset(0x88)]
    [Source("93C910 creates it for the physics world, 93CE50 frees it")]
    public nint StreamAllocator;

    /// <summary>Buffers for the bodies, motions and constraints</summary>
    [FieldOffset(0x90)]
    [Source("constructor 939B10 creates it; 93C910 connects it to the physics world")]
    public CSHavokBufferCapacity* BufferCapacity;

    /// <summary>Physics world of the game</summary>
    [FieldOffset(0x98)]
    [Source("93C910 creates it; used by nearly all ray and shape casts")]
    public FrpgPhysWorld* PhysWorld;

    /// <summary>Whether the next step of the physics world is left out</summary>
    [FieldOffset(0xA0)]
    [Source("93BDF0 sets it, called at the end of A74DC0 when the caller's flag (318 of MoveMapStep) is 0; 93D540 then leaves out the Collide and Physics parts of the world step, and 93D4B0 clears it")]
    public bool SkipPhysicsStep;

    /// <summary>
    /// Decides which bodies collide<br/>
    /// Points to a hknpConstraintCollisionFilter<br/>
    /// </summary>
    [FieldOffset(0xA8)]
    [Source("class created in 93C540")]
    public nint CollisionFilter;

    /// <summary>The game's own collision rules, used by physics queries and, through CollisionFilter, by the bodies</summary>
    [FieldOffset(0xB0)]
    [Source("class created by 9328F0; 93C540 also puts it inside CollisionFilter")]
    public FrpgCollisionFilter* GameCollisionFilter;

    /// <summary>
    /// Context of Havok's visual debugger. Always null in this game.<br/>
    /// Points to a hknpProcessContext<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("class created in 93C0E0, only when there is a visual debugger, which this game never creates")]
    public nint VisualDebuggerContext;

    /// <summary>Task graph for moving character proxies</summary>
    [FieldOffset(0xC0)]
    [Source("93C760 creates it; first graph that 93BB50 runs")]
    public nint ProxyTaskGraph;

    /// <summary>Character proxies to move in this step</summary>
    [FieldOffset(0xC8)]
    [Source("hkArray of 30h-byte entries added by 93BC20")]
    public nint ProxyRequests;

    /// <summary>Number of character proxies to move</summary>
    [FieldOffset(0xD0)]
    [Source("size of that hkArray, raised by 93BC20")]
    public int ProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xD4)]
    [Source("capacity of that hkArray, compared in 93BC20")]
    public uint ProxyRequestCapacity;

    /// <summary>Number of character proxies moved in the last step</summary>
    [FieldOffset(0xD8)]
    [Source("93BB50 stores the number it worked on; debug menu text \"character proxy integrate count\" in 93CA90; 93CFD0 uses the last count as the most threads for the next step")]
    public int ProxyIntegrateCount;

    /// <summary>Task graph for the proxies that bring an extra object</summary>
    [FieldOffset(0xE0)]
    [Source("93C760 creates it; second graph that 93BB50 runs")]
    public nint LinkedProxyTaskGraph;

    /// <summary>Proxies with an extra object to move in this step</summary>
    [FieldOffset(0xE8)]
    [Source("hkArray of 30h-byte entries added by 93BC20")]
    public nint LinkedProxyRequests;

    /// <summary>Number of proxies with an extra object</summary>
    [FieldOffset(0xF0)]
    [Source("size of that hkArray, raised by 93BC20")]
    public int LinkedProxyRequestCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xF4)]
    [Source("capacity of that hkArray, compared in 93BC20")]
    public uint LinkedProxyRequestCapacity;

    /// <summary>Number of proxies with an extra object moved in the last step</summary>
    [FieldOffset(0xF8)]
    [Source("93BB50 stores the number it worked on for the second graph")]
    public int LinkedProxyIntegrateCount;

    /// <summary>Extra object of each of these proxies</summary>
    [FieldOffset(0x100)]
    [Source("hkArray of pointers that 93BC20 fills together with LinkedProxyRequests")]
    public nint LinkedProxyObjects;

    /// <summary>Number of extra objects</summary>
    [FieldOffset(0x108)]
    [Source("size of that hkArray, compared in 93BC20")]
    public int LinkedProxyObjectCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0x10C)]
    [Source("capacity of that hkArray, compared in 93BC20")]
    public uint LinkedProxyObjectCapacity;

    [FieldOffset(0x110)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    /// <summary>Steps the physics world every frame</summary>
    [FieldOffset(0x138)]
    [Source("93C0E0 starts it with 93C0C0, which runs the Collide and Physics parts of the world in 93D540")]
    public SprjEzUpdateTask_SprjEzTask PhysicsStepTask;

    /// <summary>Waits every frame until the task scheduler has finished and stops it, then steps the visual debugger if there is one</summary>
    [FieldOffset(0x160)]
    [Source("93C0E0 starts it with 93C0B0; 93D4B0 then waits for the work of TaskScheduler (104B0A0) and would step the visual debugger")]
    public SprjEzUpdateTask_SprjEzTask DebuggerStepTask;

    /// <summary>Adds and removes the bodies that cloth collides with</summary>
    [FieldOffset(0x188)]
    [Source("93C0E0 starts it with a function that calls 1045F10, which adds and removes the waiting bodies")]
    public SprjEzUpdateTask_SprjEzTask ClothBodiesTask;

    /// <summary>Starts the cloth simulation of the frame</summary>
    [FieldOffset(0x1B0)]
    [Source("93C0E0 starts it with a function that calls 1045FF0, which starts the cloth jobs")]
    public SprjEzUpdateTask_SprjEzTask ClothStepStartTask;

    /// <summary>Finishes the cloth simulation of the frame</summary>
    [FieldOffset(0x1D8)]
    [Source("93C0E0 starts it with a function that calls 1045E30, which waits for the cloth jobs")]
    public SprjEzUpdateTask_SprjEzTask ClothStepEndTask;

    /// <summary>Starts writing the cloth's vertices for drawing</summary>
    [FieldOffset(0x200)]
    [Source("93C0E0 starts it with a function that calls 1045EC0")]
    public SprjEzUpdateTask_SprjEzTask ClothVertexStartTask;

    /// <summary>Finishes writing the cloth's vertices for drawing</summary>
    [FieldOffset(0x228)]
    [Source("93C0E0 starts it with a function that calls 1045DB0")]
    public SprjEzUpdateTask_SprjEzTask ClothVertexEndTask;

    /// <summary>Largest impulse the constraints of an object's physics may use; negative leaves them as they are</summary>
    [FieldOffset(0x250)]
    [Source("debug menu text \"max impulse\" in 93CA90; 7141E0 writes it into the constraints of an object's physics when it isn't negative; 5 at the start")]
    public float MaxContactImpulse;

    /// <summary>Whether cloth collides with ragdoll bodies</summary>
    [FieldOffset(0x254)]
    [Source("setting Havok.ClothRagdollRigidbodyCollision in constructor 939B10; debug menu option in 93CA90; 954F10 checks it")]
    public bool ClothCollidesWithRagdoll;

    /// <summary>How character proxies are moved: 0 on one thread, 1 the ground check on one thread and the movement on several, 2 both on several threads. A single proxy is always moved on one thread.</summary>
    [FieldOffset(0x256)]
    [Source("debug menu text \"update type\" in 93CA90 with the choices single thread, integrate on several threads, checkSupport and integrate on several threads (list 2A06540); 93CFD0 picks the way by it; 2 at the start")]
    public byte ProxyUpdateType;
}
