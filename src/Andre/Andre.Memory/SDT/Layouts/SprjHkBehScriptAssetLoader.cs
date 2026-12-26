using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehScriptAssetLoader. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehScriptAssetLoader", Vtable = 0x2B758A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct SprjHkBehScriptAssetLoader
{
    [FieldOffset(0x0)]
    public hkbScriptAssetLoader Base;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: compared with 10h.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
