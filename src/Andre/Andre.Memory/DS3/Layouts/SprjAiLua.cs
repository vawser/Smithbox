using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjAiLua</summary>
[GameClass("NS_SPRJ::SprjAiLua", Vtable = 0x2766060, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct SprjAiLua
{
    [FieldOffset(0x0)]
    public ScriptLuaBase Base;

    [FieldOffset(0xC8)]
    public float Unk_C8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x108)]
    public ulong Unk_108;
}
