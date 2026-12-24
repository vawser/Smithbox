using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>What KatanaMainApp points to at 0x330. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("KatanaMainApp+330")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F8)]
public unsafe struct KatanaMainApp_330
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public Memory Memory;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public Texture2D Texture2D;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0x1C0)]
    public byte Unk_1C0;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1C8)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x200)]
    public nint DLLifecycleAdapter_DLPlainLightMutex_200;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    [FieldOffset(0x298)]
    public uint Unk_298;

    [FieldOffset(0x2B0)]
    public float Unk_2B0;

    [FieldOffset(0x2B4)]
    public float Unk_2B4;

    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x2D8)]
    public ulong Unk_2D8;

    [FieldOffset(0x2E0)]
    public uint Unk_2E0;

    [FieldOffset(0x2E4)]
    public uint Unk_2E4;

    /// <summary>Points to a AppFlverShaderInfoTable</summary>
    [FieldOffset(0x2F0)]
    public nint AppFlverShaderInfoTable;
}
