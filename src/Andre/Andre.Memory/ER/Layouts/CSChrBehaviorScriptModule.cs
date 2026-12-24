using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorScriptModule. Answers the behaviour script's env and act commands</summary>
[GameClass("CS::CSChrBehaviorScriptModule", Vtable = 0x2A38508, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrBehaviorScriptModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Carries out act, which changes the character.</summary>
    [FieldOffset(0x10)]
    [Source("function 421330 hands it the act commands")]
    public nint ActHandler;

    /// <summary>Answers env, which asks about the character.</summary>
    [FieldOffset(0x18)]
    [Source("function 4213A0 hands it the env commands")]
    public nint EnvHandler;
}
