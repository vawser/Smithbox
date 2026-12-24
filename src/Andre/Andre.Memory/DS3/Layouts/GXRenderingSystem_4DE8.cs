using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXSR::GXRenderingSystem points to at 0x4DE8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+4DE8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEA8)]
public unsafe struct GXRenderingSystem_4DE8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public nint Unk_8;

    [FieldOffset(0x10)]
    public nint Unk_10;

    [FieldOffset(0x18)]
    public nint Unk_18;

    /// <summary>Points to a GXSR::GXAOFieldsRenderer</summary>
    [FieldOffset(0x20)]
    public nint GXAOFieldsRenderer;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x860)]
    public ulong Unk_860;

    [FieldOffset(0x868)]
    public ulong Unk_868;

    [FieldOffset(0x870)]
    public ulong Unk_870;

    [FieldOffset(0x878)]
    public ulong Unk_878;

    [FieldOffset(0x880)]
    public ulong Unk_880;

    [FieldOffset(0x888)]
    public ulong Unk_888;

    [FieldOffset(0x890)]
    public ulong Unk_890;

    [FieldOffset(0x898)]
    public ulong Unk_898;

    [FieldOffset(0x8A0)]
    public ulong Unk_8A0;

    [FieldOffset(0x8A8)]
    public ulong Unk_8A8;

    [FieldOffset(0x8B0)]
    public ulong Unk_8B0;

    [FieldOffset(0x8B8)]
    public ulong Unk_8B8;

    [FieldOffset(0x8C0)]
    public ulong Unk_8C0;

    [FieldOffset(0x8D0)]
    public ulong Unk_8D0;

    [FieldOffset(0x918)]
    public ulong Unk_918;

    [FieldOffset(0x9B0)]
    public ulong Unk_9B0;

    [FieldOffset(0x9B8)]
    public uint Unk_9B8;

    [FieldOffset(0x9BC)]
    public float Unk_9BC;

    [FieldOffset(0x9C0)]
    public float Unk_9C0;

    [FieldOffset(0x9C4)]
    public uint Unk_9C4;

    [FieldOffset(0x9C8)]
    public float Unk_9C8;

    [FieldOffset(0x9CC)]
    public float Unk_9CC;

    [FieldOffset(0x9D8)]
    public ulong Unk_9D8;

    [FieldOffset(0x9E0)]
    public DLLifecycleAdapter_DLPlainSpinLock DLLifecycleAdapter_DLPlainSpinLock;
}
