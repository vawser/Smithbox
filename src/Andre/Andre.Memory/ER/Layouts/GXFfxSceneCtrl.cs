using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFFX::GXFfxSceneCtrl</summary>
[GameClass("GXFFX::GXFfxSceneCtrl", Vtable = 0x305F888, Size = 0x2E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E0)]
public unsafe struct GXFfxSceneCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public GXFfxManager* GXFfxManager;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x3C)] public uint Unk_3C;
    [FieldOffset(0x44)] public byte Unk_44;

    /// <summary>Points to a CS::CSFfxSoundManager</summary>
    [FieldOffset(0x48)] public nint FfxSoundManager;
    [FieldOffset(0x50)] public uint Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public uint Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x7F)] public uint Unk_7F;
    [FieldOffset(0x87)] public uint Unk_87;
    [FieldOffset(0x8F)] public uint Unk_8F;
    [FieldOffset(0xF0)] public uint Unk_F0;
    [FieldOffset(0x118)] public CSSfx_1A0* Unk_118;
    [FieldOffset(0x160)] public uint Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public byte Unk_170;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public uint Unk_188;
    [FieldOffset(0x18C)] public uint Unk_18C;
    [FieldOffset(0x190)] public uint Unk_190;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x1D8)] public ulong Unk_1D8;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
    [FieldOffset(0x1E8)] public ulong Unk_1E8;
    [FieldOffset(0x1F8)] public byte Unk_1F8;
    [FieldOffset(0x1FF)] public byte Unk_1FF;
    [FieldOffset(0x203)] public byte Unk_203;
    [FieldOffset(0x204)] public byte Unk_204;
    [FieldOffset(0x20C)] public float Unk_20C;
    [FieldOffset(0x210)] public ulong Unk_210;
    [FieldOffset(0x278)] public ulong Unk_278;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x294)] public uint Unk_294;
    [FieldOffset(0x2C8)] public ulong Unk_2C8;
}
