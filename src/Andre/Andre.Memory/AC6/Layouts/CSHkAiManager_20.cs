using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSHkAiManager points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSHkAiManager+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x384)]
public unsafe struct CSHkAiManager_20
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Points to a hkaiWorld</summary>
    [FieldOffset(0x160)]
    public nint hkaiWorld;

    /// <summary>Points to a hkaiStreamingCollection</summary>
    [FieldOffset(0x168)]
    public nint hkaiStreamingCollection;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x190)]
    public nint Unk_190;

    [FieldOffset(0x198)]
    public nint Unk_198;

    /// <summary>Points to a hkReferencedObject</summary>
    [FieldOffset(0x1A0)]
    public nint hkReferencedObject;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public uint Unk_1E0;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F0)]
    public uint Unk_1F0;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public uint Unk_200;

    [FieldOffset(0x204)]
    public uint Unk_204;

    [FieldOffset(0x208)]
    public nint Unk_208;

    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x37D)]
    public byte Unk_37D;

    [FieldOffset(0x380)]
    public float Unk_380;
}
