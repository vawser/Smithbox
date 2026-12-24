using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD410. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+D410")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCD0)]
public unsafe struct GXRenderingSystem_D410
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public nint Unk_8;
    [FieldOffset(0x10)] public nint Unk_10;
    [FieldOffset(0x18)] public nint Unk_18;

    /// <summary>Points to a GXSR::GXAOFieldsRenderer</summary>
    [FieldOffset(0x20)] public nint GXAOFieldsRenderer;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x860)] public ulong Unk_860;
    [FieldOffset(0x868)] public ulong Unk_868;
    [FieldOffset(0x870)] public ulong Unk_870;
    [FieldOffset(0x878)] public ulong Unk_878;
    [FieldOffset(0x880)] public ulong Unk_880;
    [FieldOffset(0x888)] public ulong Unk_888;
    [FieldOffset(0x890)] public ulong Unk_890;
    [FieldOffset(0x898)] public ulong Unk_898;
    [FieldOffset(0x8A0)] public ulong Unk_8A0;
    [FieldOffset(0x8A8)] public ulong Unk_8A8;
    [FieldOffset(0x8B0)] public ulong Unk_8B0;
    [FieldOffset(0x8B8)] public ulong Unk_8B8;
    [FieldOffset(0x8C0)] public ulong Unk_8C0;
    [FieldOffset(0x8C8)] public ulong Unk_8C8;
    [FieldOffset(0x8D0)] public ulong Unk_8D0;
    [FieldOffset(0x8F0)] public ulong Unk_8F0;
    [FieldOffset(0x8F8)] public ulong Unk_8F8;
    [FieldOffset(0x900)] public ulong Unk_900;
    [FieldOffset(0x910)] public ulong Unk_910;
    [FieldOffset(0x9F0)] public ulong Unk_9F0;
    [FieldOffset(0xBB0)] public ulong Unk_BB0;
    [FieldOffset(0xC90)] public ulong Unk_C90;
    [FieldOffset(0xC9C)] public uint Unk_C9C;
    [FieldOffset(0xCA0)] public uint Unk_CA0;
    [FieldOffset(0xCA4)] public float Unk_CA4;
    [FieldOffset(0xCA8)] public float Unk_CA8;
    [FieldOffset(0xCAC)] public uint Unk_CAC;
    [FieldOffset(0xCB0)] public float Unk_CB0;
    [FieldOffset(0xCB4)] public float Unk_CB4;
    [FieldOffset(0xCBC)] public float Unk_CBC;
    [FieldOffset(0xCC8)] public ulong Unk_CC8;
}
