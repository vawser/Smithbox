using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::SceneObjProxy. Object of a Scaleform menu that the game reads or changes</summary>
[GameClass("AppMenu::SceneObjProxy", Vtable = 0x2AA7088, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SceneObjProxy
{
    [FieldOffset(0x0)]
    public ComponentProxy Base;

    /// <summary>Not named yet. Seen: set to the result of C663D0; set to AppMenu::SceneObjProxy+20; copied to another object.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>The Scaleform object itself</summary>
    [FieldOffset(0x28)]
    [Source("C66770 and C66930 build it from the object handed over")]
    public SprjScaleformValue Object;
}
