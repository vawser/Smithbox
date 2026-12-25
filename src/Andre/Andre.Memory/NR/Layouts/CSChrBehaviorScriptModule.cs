using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorScriptModule</summary>
[GameClass("CS::CSChrBehaviorScriptModule", Vtable = 0x2C10068, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrBehaviorScriptModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Carries out act, which changes the character.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 407CF0 makes it with 3F57E0; its function 3F5960 carries out the act commands")]
    public nint ActHandler;

    /// <summary>Answers env, which asks about the character.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 407CF0 makes it with 3F78D0; its functions answer the env commands")]
    public nint EnvHandler;
}
