using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSgCompositeScene. Its size isn't known: the struct ends at the last field found. A scene made of several scenes that are drawn together.</summary>
[GameClass("GXSR::GXSgCompositeScene")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXSgCompositeScene
{
    [FieldOffset(0x18)]
    [Source("1D41D80 frees the list with it")]
    public nint SceneAllocator;

    /// <summary>List of the scenes drawn together.</summary>
    [FieldOffset(0x20)]
    [Source("1D41F40 adds a scene unless it is already listed")]
    public nint ScenesBegin;

    [FieldOffset(0x28)]
    [Source("1D41F40 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x30)]
    [Source("1D41F40 grows the list when ScenesEnd reaches it")]
    public nint ScenesCapacityEnd;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;
}
