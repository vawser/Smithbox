using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>FeLayoutSceneLinked</summary>
[GameClass("FeLayoutSceneLinked", Vtable = 0x11D6420, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FeLayoutSceneLinked
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public FeLayoutSceneLinked_28* Unk_28;

    [FieldOffset(0x30)]
    public FeLayoutSceneLinked* Unk_30;

    [FieldOffset(0x38)]
    public FeLayoutSceneLinked* Unk_38;
}
