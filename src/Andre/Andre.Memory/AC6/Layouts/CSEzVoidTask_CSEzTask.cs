using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzVoidTask&lt;CS::CSEzTask,*&gt;. A task that calls a member function of its owner.</summary>
[GameClass("CS::CSEzVoidTask<CS::CSEzTask,*>", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzVoidTask_CSEzTask
{
    /// <summary>The object that runs the task.</summary>
    [FieldOffset(0x18)]
    [Source("9793D0 sets it to the WorldChrMan it builds, for each of its tasks")]
    public nint Owner;

    /// <summary>Member function the task calls.</summary>
    [FieldOffset(0x20)]
    [Source("9793D0 stores a different function for each of its tasks; run function 97EC90 jumps to it with Owner")]
    public nint Function;
}
