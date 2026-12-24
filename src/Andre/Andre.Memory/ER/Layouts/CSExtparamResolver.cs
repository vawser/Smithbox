using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSExtparamResolver. Finds the value of a named parameter for scripts and effects</summary>
[GameClass("CS::CSExtparamResolver", Vtable = 0x2A7B6E0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSExtparamResolver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The next resolver to ask; null for the last</summary>
    [FieldOffset(0x8)]
    [Source("asked when this one does not know the parameter")]
    public CSExtparamResolver* NextResolver;
}
