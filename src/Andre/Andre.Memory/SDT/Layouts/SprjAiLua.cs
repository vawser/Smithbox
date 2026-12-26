using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiLua. The Lua state of the AI scripts.</summary>
[GameClass("NS_SPRJ::SprjAiLua", Vtable = 0x296A1E8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct SprjAiLua
{
    [FieldOffset(0x0)]
    public ScriptLuaBase Base;

    /// <summary>Seconds until the next clean-up of Lua memory.</summary>
    [FieldOffset(0xC8)]
    [Source("645D50 counts it down by the frame time and then starts the collection; debug menu text CGTimer")]
    public float GarbageCollectTimer;

    [FieldOffset(0xD0)]
    [Source("645200 and 645D50 hold it while they use the Lua state")]
    public DLPlainLightMutex Lock;
}
