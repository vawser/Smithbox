using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSFileImp points to at 0x40. It has no vtable, so the game doesn't tell its name. The worker that turns loaded files into resources; there is only one in Nightreign</summary>
[GameClass("CS::CSFileImp+40", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct LoadProcessWorkers
{
    /// <summary>Worker named LoadProcess_M</summary>
    [FieldOffset(0x0)]
    [Source("1DAC50 makes it with the thread name LoadProcess_M; load processors such as 1D9960 post to it")]
    public CSEzWork* WorkerM;
}
