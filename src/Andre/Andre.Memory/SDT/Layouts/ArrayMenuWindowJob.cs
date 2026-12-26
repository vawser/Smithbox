using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::ArrayMenuWindowJob. Menu job that runs several window jobs at once</summary>
[GameClass("AppMenu::ArrayMenuWindowJob", Vtable = 0x2AF36B8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct ArrayMenuWindowJob
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>First of the job pointers, which follow one another</summary>
    [FieldOffset(0x10)]
    [Source("D88350 updates each job from here on")]
    public nint FirstJob;

    /// <summary>Number of jobs from FirstJob on</summary>
    [FieldOffset(0x58)]
    [Source("D88350 stops there")]
    public long JobCount;
}
