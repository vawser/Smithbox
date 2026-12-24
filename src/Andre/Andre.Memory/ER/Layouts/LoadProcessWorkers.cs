using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFileImp points to at 0x40. It has no vtable, so the game doesn't tell its name. The two workers that turn loaded files into resources</summary>
[GameClass("CS::CSFileImp+40", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct LoadProcessWorkers
{
    /// <summary>Worker named LoadProcess_S</summary>
    [FieldOffset(0x0)]
    [Source("made with the thread name LoadProcess_S")]
    public CSEzWork* WorkerS;

    /// <summary>Worker named LoadProcess_M</summary>
    [FieldOffset(0x8)]
    [Source("made with the thread name LoadProcess_M; the load processors post to it")]
    public CSEzWork* WorkerM;
}
