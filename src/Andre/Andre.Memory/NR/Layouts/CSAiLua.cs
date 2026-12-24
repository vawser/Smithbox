using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSAiLua. The Lua state of the AI scripts.</summary>
[GameClass("CS::CSAiLua", Vtable = 0x2C06A98, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSAiLua
{
    [FieldOffset(0x0)]
    public ScriptLuaBase Base;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0xC8)]
    public nint DLAllocator;

    [FieldOffset(0xD0)]
    [Source("371910 counts it down by the frame time and then starts the collection")]
    public float GarbageCollectTimer;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
