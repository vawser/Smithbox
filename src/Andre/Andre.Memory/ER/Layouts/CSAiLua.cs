using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiLua. The Lua state of the AI scripts.</summary>
[GameClass("CS::CSAiLua", Vtable = 0x2A26F68, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSAiLua
{
    [FieldOffset(0x0)]
    public ScriptLuaBase Base;

    [FieldOffset(0xC8)]
    [Source("371910 counts it down by the frame time and then starts the collection")]
    public float GarbageCollectTimer;

    /// <summary>Handle to wait for the garbage collection job.</summary>
    [FieldOffset(0xD0)]
    [Source("371910 makes it for the CSAiLuaCollectGabageFragmaent job")]
    public nint GarbageCollectWork;

    /// <summary>Debug switch, off by default.</summary>
    [FieldOffset(0xD8)]
    [Source("371910 starts a collection at each call without waiting for GarbageCollectTimer when it is set; only the constructor writes it")]
    public bool AlwaysCollectsGarbage;
}
