using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScaleformImp</summary>
[GameClass("CS::CSScaleformImp", Vtable = 0x3B06BD0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSScaleformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSScaleformSystem* ScaleformSystem;

    /// <summary>True to leave out one update of the menus</summary>
    [FieldOffset(0x10)]
    [Source("11ED4F0 sets it while a cutscene waits; 15F3810 leaves out the update when it is set and clears it")]
    public bool SkipNextUpdate;
}
