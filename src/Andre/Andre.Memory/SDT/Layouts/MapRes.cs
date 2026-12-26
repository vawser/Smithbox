using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MapRes. Loads the files of one map piece</summary>
[GameClass("NS_SPRJ::MapRes", Vtable = 0x29E2DD0, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct MapRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>What shall be loaded: 0 nothing, 1 the model, 2 also the low textures, 3 also the high textures.</summary>
    [FieldOffset(0x10)]
    [Source("859CF0 compares it with 0 to 3 to choose the next step; debug text 859810 prints it as target, with names of its own")]
    public int TargetState;

    /// <summary>Seconds in the present step.</summary>
    [FieldOffset(0x14)]
    [Source("859C40 adds the frame time and starts at 0 again when the step changes; debug text 859810 prints it as time")]
    public float StepTime;

    /// <summary>Present loading step; -1 at the start. 1 nothing loaded, 2 to 5 model, 6 to 9 low textures, 10 to 13 change from low to high textures, 14 to 17 high textures, 18 end; in each group begin, wait, done, release.</summary>
    [FieldOffset(0x78)]
    [Source("debug text 859810 prints it as stepNo with its name; 859CF0 runs it")]
    public int Step;

    /// <summary>Loading step of the next update.</summary>
    [FieldOffset(0x7C)]
    [Source("859CF0 copies it to Step before it runs the step")]
    public int NextStep;
}
