using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrBehaviorScriptModule. Answers the behaviour script's env and act commands</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorScriptModule", Vtable = 0x2A7A3B8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjChrBehaviorScriptModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Carries out act, which changes the character.</summary>
    [FieldOffset(0x10)]
    [Source("B4E4E0 hands it the act commands")]
    public nint ActHandler;

    /// <summary>Answers env, which asks about the character.</summary>
    [FieldOffset(0x18)]
    [Source("B4E560 hands it the env commands")]
    public nint EnvHandler;
}
