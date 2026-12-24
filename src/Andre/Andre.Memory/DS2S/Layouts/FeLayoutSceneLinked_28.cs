using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>What FeLayoutSceneLinked points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("FeLayoutSceneLinked+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FeLayoutSceneLinked_28
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>Points to a FeComponentScene</summary>
    [FieldOffset(0x30)]
    public nint FeComponentScene;
}
