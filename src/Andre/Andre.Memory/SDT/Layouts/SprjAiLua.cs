using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiLua</summary>
[GameClass("NS_SPRJ::SprjAiLua", Vtable = 0x296A1E8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct SprjAiLua
{
    [FieldOffset(0x0)]
    public ScriptLuaBase Base;

    [FieldOffset(0xC8)]
    public float Unk_C8;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLPlainLightMutex;
}
