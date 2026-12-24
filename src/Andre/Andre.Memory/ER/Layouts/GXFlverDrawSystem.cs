using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXFlverDrawSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x2F1B680)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1108)]
public unsafe struct GXFlverDrawSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x30)] public GXTexture2D GXTexture2D;
    [FieldOffset(0xA0)] public GXTexture2D GXTexture2D_A0;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x198)] public ulong Unk_198;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1D8)] public ulong Unk_1D8;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x208)] public ulong Unk_208;
    [FieldOffset(0x210)] public ulong Unk_210;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x220)] public ulong Unk_220;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x350)] public ulong Unk_350;
    [FieldOffset(0x450)] public ulong Unk_450;
    [FieldOffset(0x458)] public nint Unk_458;
    [FieldOffset(0x488)] public ulong Unk_488;
    [FieldOffset(0x490)] public ulong Unk_490;
    [FieldOffset(0x4A8)] public ulong Unk_4A8;
    [FieldOffset(0x4B0)] public nint Unk_4B0;
    [FieldOffset(0x4B8)] public nint Unk_4B8;
    [FieldOffset(0x4C0)] public ulong Unk_4C0;
    [FieldOffset(0x4C8)] public ulong Unk_4C8;
    [FieldOffset(0x4D0)] public ulong Unk_4D0;
    [FieldOffset(0x4D8)] public ulong Unk_4D8;
    [FieldOffset(0x4E0)] public ulong Unk_4E0;
    [FieldOffset(0x4E8)] public ulong Unk_4E8;
    [FieldOffset(0x518)] public ulong Unk_518;
    [FieldOffset(0x548)] public ulong Unk_548;
    [FieldOffset(0x5A0)] public ulong Unk_5A0;
    [FieldOffset(0x5F8)] public ulong Unk_5F8;
    [FieldOffset(0x650)] public ulong Unk_650;
    [FieldOffset(0x6A8)] public ulong Unk_6A8;
    [FieldOffset(0x700)] public ulong Unk_700;

    /// <summary>Points to a GXBS::TGXStructuredBuffer&lt;GXSR::GXRC_TB_WIND&gt;</summary>
    [FieldOffset(0x768)] public nint TGXStructuredBuffer_GXRC_TB_WIND;
    [FieldOffset(0x7A0)] public ulong Unk_7A0;
    [FieldOffset(0x7B0)] public ulong Unk_7B0;
    [FieldOffset(0x7C0)] public ulong Unk_7C0;
    [FieldOffset(0x7D8)] public ulong Unk_7D8;
    [FieldOffset(0x7F8)] public nint Unk_7F8;
    [FieldOffset(0x828)] public nint Unk_828;
    [FieldOffset(0x858)] public ulong Unk_858;
    [FieldOffset(0x860)] public ulong Unk_860;
    [FieldOffset(0x870)] public ulong Unk_870;
    [FieldOffset(0xC58)] public ulong Unk_C58;
    [FieldOffset(0x1058)] public ulong Unk_1058;
    [FieldOffset(0x1060)] public ulong Unk_1060;
    [FieldOffset(0x1078)] public nint Unk_1078;
    [FieldOffset(0x1080)] public byte Unk_1080;
    [FieldOffset(0x1088)] public ulong Unk_1088;
    [FieldOffset(0x1090)] public ulong Unk_1090;
    [FieldOffset(0x1098)] public ulong Unk_1098;
    [FieldOffset(0x10C0)] public ulong Unk_10C0;
    [FieldOffset(0x10C8)] public ulong Unk_10C8;
    [FieldOffset(0x10D0)] public ulong Unk_10D0;
    [FieldOffset(0x10E0)] public ulong Unk_10E0;
    [FieldOffset(0x10E8)] public ulong Unk_10E8;
    [FieldOffset(0x10F0)] public ulong Unk_10F0;
    [FieldOffset(0x1100)] public GXDepthStencilBuffer* GXDepthStencilBuffer;
}
