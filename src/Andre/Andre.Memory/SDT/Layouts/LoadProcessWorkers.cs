using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFileImp points to at 0x40. It has no vtable, so the game doesn't tell its name. Holds the worker that turns loaded files into resources; Sekiro fills only one of the two places</summary>
[GameClass("NS_SPRJ::SprjFileImp+40")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct LoadProcessWorkers
{
    /// <summary>Place of a second worker; always null in Sekiro</summary>
    [FieldOffset(0x0)]
    [Source("inferred: 722CA0 only sets it to null, 722DA0 frees it like WorkerM; the exe has no thread name for it")]
    public CSEzWork* WorkerS;

    /// <summary>Worker named LoadProcess_M</summary>
    [FieldOffset(0x8)]
    [Source("722CA0 makes it with the thread name LoadProcess_M; the load processors, such as 7162A0, use it")]
    public CSEzWork* WorkerM;
}
