using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXFogVolume</summary>
[GameClass("GXSR::GXFogVolume", Vtable = 0x2F14C70, Size = 0x1A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct GXFogVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set through 1A2E690 to GXSR::GXRenderingSystem+C510, by 1A95ED0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to a table of 8-byte steps (UInt16); points to a table of 8-byte steps (UInt32).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual A0; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual A0; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual A0; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as rcx to 1AD7630; passed as rcx to 1AD7770; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: passed as rcx to 1AD07C0; passed as rcx to 1AD08C0; tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1AF1D90; tested for 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: passed as rcx to 1AF1CA0; tested for 0; set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x170)]
    public QualitySettingsMessageListener QualitySettingsMessageListener;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; points to an object: calls its virtual 10.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;
}
