using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6E)]
public unsafe struct CSHkBehManager
{
    /// <summary>Heap of the behavior manager</summary>
    [FieldOffset(0x0)]
    [Source("constructor C1F300 stores the heap in it")]
    public nint Allocator;

    /// <summary>Havok behavior world that runs all behavior graphs</summary>
    [FieldOffset(0x8)]
    [Source("created by C20F80 in C20850, stepped in C207D0")]
    public CSHkBehWorld* BehaviorWorld;

    /// <summary>Havok scheduler of the tasks</summary>
    [FieldOffset(0x10)]
    [Source("constructor C1F300; same four pointers as in the Havok manager (C58A50)")]
    public nint TaskScheduler;

    /// <summary>
    /// Queue of the Havok tasks<br/>
    /// Points to a hkDefaultTaskQueue<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor C1F300; same four pointers as in the Havok manager (C58A50)")]
    public nint TaskQueue;

    /// <summary>
    /// Threads that run the Havok tasks<br/>
    /// Points to a CS::CSHkCpuThreadPool<br/>
    /// </summary>
    [FieldOffset(0x20)]
    [Source("constructor C1F300; same four pointers as in the Havok manager (C58AD0)")]
    public nint ThreadPool;

    /// <summary>Pointer to the way tasks run: 0 on one thread, 1 task queue, 2 task scheduler</summary>
    [FieldOffset(0x28)]
    [Source("constructor C1F300; points at the int that C58BF0 tests")]
    public nint ThreadMode;

    /// <summary>Told by the behavior world about its events</summary>
    [FieldOffset(0x30)]
    [Source("constructor C1F300 creates it")]
    public CSHkBehWorldListener* WorldListener;

    /// <summary>Builds the behavior characters while their files load</summary>
    [FieldOffset(0x38)]
    [Source("destroyed through C13CA0, updated in C20790")]
    public CSHkBehCharaCreater* CharacterCreator;

    /// <summary>First scene modifier of the behavior world</summary>
    [FieldOffset(0x40)]
    [Source("constructor C1F300 creates it")]
    public CSHkBehStartSceneModifier* StartSceneModifier;

    /// <summary>Scene modifier that moves the character proxies</summary>
    [FieldOffset(0x48)]
    [Source("constructor C1F300 creates it")]
    public CSHkBehCharaProxySceneModifier* CharaProxySceneModifier;

    /// <summary>Scene modifier for foot IK</summary>
    [FieldOffset(0x50)]
    [Source("constructor C1F300 creates it")]
    public CSHkBehFootIkSceneModifier* FootIkSceneModifier;

    /// <summary>Scene modifier for hand IK</summary>
    [FieldOffset(0x58)]
    [Source("constructor C1F300 creates it")]
    public CSHkBehHandIkSceneModifier* HandIkSceneModifier;

    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x68)]
    public int Unk_68;

    /// <summary>Whether behaviors are run on several threads</summary>
    [FieldOffset(0x6C)]
    [Source("C207D0 then runs \"TthkbWorld::customStepMultithreaded\", else \"stepSingleThreaded\"")]
    public bool IsMultithreaded;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6D)]
    public byte Unk_6D;
}
