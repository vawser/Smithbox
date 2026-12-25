using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRemoImp. Access to the cutscene manager.</summary>
[GameClass("CS::CSRemoImp", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSRemo
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSRemoImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("the constructor makes a CSRemoMan; 11DD580 asks it whether a cutscene shows its picture")]
    public CSRemoMan* RemoMan;
}
