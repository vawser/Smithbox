using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSFileImp points to at 0x40. It has no vtable, so the game doesn't tell its name. The two workers that turn loaded files into resources</summary>
[GameClass("CS::CSFileImp+40")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct LoadProcessWorkers
{
    /// <summary>Worker named LoadProcess_S</summary>
    [FieldOffset(0x0)]
    [Source("42B8C0 makes it with the thread name LoadProcess_S")]
    public CSEzWork* WorkerS;

    /// <summary>Worker named LoadProcess_M</summary>
    [FieldOffset(0x8)]
    [Source("42B8C0 makes it with the thread name LoadProcess_M; the load processors post to it, as 41CA30 and 4282D0")]
    public CSEzWork* WorkerM;
}
