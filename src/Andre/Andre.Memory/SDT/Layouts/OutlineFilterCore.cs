using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXBS::GXOutlineFilter points to at 0x8. It has no vtable, so the game doesn't tell its name. Draws outlines around the marked models, with blurred edges. The filter object only points to it.</summary>
[GameClass("GXBS::GXOutlineFilter+8", Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct OutlineFilterCore
{
    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: passed as xmm1 to 1B5C6F0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;

    /// <summary>Not named yet. Seen: passed as xmm2 to 1B5C6F0.</summary>
    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    [Source("3ADE70 makes it with C0h bytes; 3AE4C0 fills it")]
    public nint ConstantBuffer;

    [FieldOffset(0x70)]
    [Source("3ADE70 makes it; label \"Result\" in 3AF650")]
    public GXRenderTarget2D* ResultTarget;

    [FieldOffset(0x78)]
    [Source("3ADE70 takes it from the pool; label \"1stScaled\" in 3AF650")]
    public nint ScaledTarget;

    [FieldOffset(0x80)]
    [Source("3ADE70 takes it from the pool; label \"Tmp0\" in 3AF650")]
    public nint WorkTarget0;

    [FieldOffset(0x88)]
    [Source("3ADE70 takes it from the pool; label \"Tmp1\" in 3AF650")]
    public nint WorkTarget1;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xAC)]
    [Source("label \"Enable\" in 3AF650")]
    public bool IsEnabled;

    [FieldOffset(0xB0)]
    [Source("3AF650 shows it with 264630")]
    public OutlineSettings Settings;

    /// <summary>The game no longer changes Settings.</summary>
    [FieldOffset(0xF4)]
    [Source("label \"IgnoreSetParamFromOutside\" in 3AF650")]
    public bool IgnoresSettings;
}
