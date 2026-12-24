using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0x139D0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+139D0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18AD8)]
public unsafe struct GXRenderingSystem_139D0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x2C8)] public ulong Unk_2C8;
    [FieldOffset(0x2E0)] public ulong Unk_2E0;
    [FieldOffset(0x2F0)] public ulong Unk_2F0;
    [FieldOffset(0x300)] public uint Unk_300;
    [FieldOffset(0x304)] public uint Unk_304;
    [FieldOffset(0xC0C9)] public byte Unk_C0C9;

    /// <summary>Points to a GXBS::GXTextureCube</summary>
    [FieldOffset(0xC4B0)] public nint GXTextureCube;

    /// <summary>Points to a GXBS::GXTextureCube</summary>
    [FieldOffset(0xC4B8)] public nint GXTextureCube_C4B8;
    [FieldOffset(0xC4C0)] public uint Unk_C4C0;
    [FieldOffset(0xC4C4)] public uint Unk_C4C4;
    [FieldOffset(0xC4C8)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
    [FieldOffset(0xC4F8)] public byte Unk_C4F8;
    [FieldOffset(0xC4F9)] public byte Unk_C4F9;
    [FieldOffset(0xC500)] public ulong Unk_C500;
    [FieldOffset(0xC508)] public ulong Unk_C508;
    [FieldOffset(0xC510)] public ulong Unk_C510;
    [FieldOffset(0xC518)] public ulong Unk_C518;
    [FieldOffset(0xC520)] public byte Unk_C520;
    [FieldOffset(0xC521)] public byte Unk_C521;
    [FieldOffset(0xC523)] public byte Unk_C523;
    [FieldOffset(0xC524)] public uint Unk_C524;
    [FieldOffset(0xC530)] public uint Unk_C530;
    [FieldOffset(0xC538)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C538;
    [FieldOffset(0xC571)] public byte Unk_C571;

    /// <summary>Points to a GXBS::GXTextureCube</summary>
    [FieldOffset(0xC578)] public nint GXTextureCube_C578;

    /// <summary>Points to a GXSR::GXEnvMapFilter</summary>
    [FieldOffset(0xC588)] public nint GXEnvMapFilter;
    [FieldOffset(0xC590)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C590;
    [FieldOffset(0xC5C0)] public byte Unk_C5C0;
    [FieldOffset(0xC5C9)] public byte Unk_C5C9;

    /// <summary>Points to a GXBS::GXTextureCube</summary>
    [FieldOffset(0xC5D0)] public nint GXTextureCube_C5D0;

    /// <summary>Points to a GXSR::GXEnvMapFilter</summary>
    [FieldOffset(0xC5E0)] public nint GXEnvMapFilter_C5E0;
    [FieldOffset(0xC5EC)] public Vector4 Unk_C5EC;
    [FieldOffset(0xC5FC)] public uint Unk_C5FC;
    [FieldOffset(0xC604)] public uint Unk_C604;
    [FieldOffset(0xC60C)] public float Unk_C60C;

    /// <summary>vtable of an embedded GXSG::IGXSgSceneContext, whose own fields aren't traced</summary>
    [FieldOffset(0xC620)] public nint IGXSgSceneContext;
    [FieldOffset(0x18AD0)] public ulong Unk_18AD0;
}
