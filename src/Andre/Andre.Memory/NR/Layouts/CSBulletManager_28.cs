using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSBulletManagerImp points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSBulletManagerImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x598)]
public unsafe struct CSBulletManager_28
{
    [FieldOffset(0x0)] public uint Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x320)] public uint Unk_320;
    [FieldOffset(0x328)] public byte Unk_328;
    [FieldOffset(0x329)] public byte Unk_329;
    [FieldOffset(0x334)] public uint Unk_334;
    [FieldOffset(0x340)] public ulong Unk_340;
    [FieldOffset(0x454)] public Vector4 Unk_454;
    [FieldOffset(0x478)] public ulong Unk_478;
    [FieldOffset(0x480)] public ulong Unk_480;
    [FieldOffset(0x488)] public ulong Unk_488;
    [FieldOffset(0x494)] public byte Unk_494;
    [FieldOffset(0x495)] public byte Unk_495;
    [FieldOffset(0x500)] public uint Unk_500;
    [FieldOffset(0x520)] public float Unk_520;
    [FieldOffset(0x528)] public ulong Unk_528;
    [FieldOffset(0x530)] public ulong Unk_530;
    [FieldOffset(0x548)] public uint Unk_548;
    [FieldOffset(0x560)] public float Unk_560;
    [FieldOffset(0x568)] public CSBulletManager_28* Unk_568;
    [FieldOffset(0x570)] public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;
    [FieldOffset(0x590)] public ulong Unk_590;
}
