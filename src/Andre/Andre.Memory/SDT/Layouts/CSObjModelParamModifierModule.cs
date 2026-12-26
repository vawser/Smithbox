using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSObjModelParamModifierModule</summary>
[GameClass("NS_SPRJ::CSObjModelParamModifierModule", Vtable = 0x29E9478, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSObjModelParamModifierModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSObjModelParamModifierModule+20; set to the result of F52280; compared with NS_SPRJ::CSObjModelParamModifierModule+20.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to the result of F51380; compared with NS_SPRJ::CSObjModelParamModifierModule+18; compared with argument r9.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
