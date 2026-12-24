using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>SceneManager</summary>
[GameClass("SceneManager", Vtable = 0x11D9988, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SceneManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
