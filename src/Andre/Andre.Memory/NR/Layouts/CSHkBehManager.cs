using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6E)]
public unsafe struct CSHkBehManager
{
    /// <summary>Havok behavior world that runs all behavior graphs</summary>
    [FieldOffset(0x8)]
    [Source("D58960 steps it each frame")]
    public CSHkBehWorld* BehaviorWorld;

    /// <summary>Havok scheduler of the tasks</summary>
    [FieldOffset(0x10)]
    [Source("D91C50 stops and starts the four pointers from here, as it does for those of the Havok manager")]
    public nint TaskScheduler;

    /// <summary>
    /// Queue of the Havok tasks<br/>
    /// Points to a hkDefaultTaskQueue<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("D58960 gives it to the step of the world; D91C50 opens and closes it")]
    public nint TaskQueue;

    /// <summary>
    /// Threads that run the Havok tasks<br/>
    /// Points to a CS::CSHkCpuThreadPool<br/>
    /// </summary>
    [FieldOffset(0x20)]
    [Source("D91C50 makes it work on the queue")]
    public nint ThreadPool;

    /// <summary>Pointer to the way tasks run: 0 on one thread, 1 task queue, 2 task scheduler</summary>
    [FieldOffset(0x28)]
    [Source("D91C50 reads and writes the int it points at")]
    public nint ThreadMode;

    /// <summary>Told by the behavior world about its events</summary>
    [FieldOffset(0x30)]
    [Source("D58E30 and D579E0 take it off the world by 15DC5D0")]
    public CSHkBehWorldListener* WorldListener;

    /// <summary>Builds the behavior characters while their files load</summary>
    [FieldOffset(0x38)]
    [Source("D57A85 releases it when the behavior manager ends; same place as in ER")]
    public nint CharacterCreator;

    /// <summary>Not named yet. Seen: passed as rcx to 181B8A0; passed as rcx to D407B0; passed as rcx to 181B9E0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x68)]
    public int Unk_68;

    /// <summary>Whether behaviors are run on several threads</summary>
    [FieldOffset(0x6C)]
    [Source("D58960 then runs \"TthkbWorld::customStepMultithreaded\", else \"stepSingleThreaded\"")]
    public bool IsMultithreaded;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6D)]
    public byte Unk_6D;
}
