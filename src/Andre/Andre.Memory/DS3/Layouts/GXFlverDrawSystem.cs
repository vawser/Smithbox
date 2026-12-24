using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXFlverDrawSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x3D42EE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1460)]
public unsafe struct GXFlverDrawSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x1F0)] public ulong Unk_1F0;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x268)] public ulong Unk_268;
    [FieldOffset(0x2C8)] public ulong Unk_2C8;
    [FieldOffset(0x2D0)] public ulong Unk_2D0;
    [FieldOffset(0x2D8)] public ulong Unk_2D8;
    [FieldOffset(0x2E0)] public ulong Unk_2E0;
    [FieldOffset(0x2E8)] public ulong Unk_2E8;
    [FieldOffset(0x2F0)] public ulong Unk_2F0;
    [FieldOffset(0x320)] public ulong Unk_320;
    [FieldOffset(0x328)] public ulong Unk_328;
    [FieldOffset(0x330)] public ulong Unk_330;
    [FieldOffset(0x338)] public ulong Unk_338;
    [FieldOffset(0x340)] public ulong Unk_340;
    [FieldOffset(0x370)] public ulong Unk_370;
    [FieldOffset(0x378)] public ulong Unk_378;
    [FieldOffset(0x380)] public ulong Unk_380;
    [FieldOffset(0x3A8)] public ulong Unk_3A8;
    [FieldOffset(0x3D0)] public ulong Unk_3D0;
    [FieldOffset(0x3F8)] public ulong Unk_3F8;
    [FieldOffset(0x438)] public ulong Unk_438;
    [FieldOffset(0x460)] public ulong Unk_460;
    [FieldOffset(0x488)] public ulong Unk_488;
    [FieldOffset(0x4B0)] public ulong Unk_4B0;
    [FieldOffset(0x4D8)] public ulong Unk_4D8;
    [FieldOffset(0x4E8)] public ulong Unk_4E8;
    [FieldOffset(0x4F0)] public ulong Unk_4F0;

    /// <summary>vtable of an embedded GXSR::IGXShadowParamContext, whose own fields aren't traced</summary>
    [FieldOffset(0x5A8)] public nint IGXShadowParamContext;
    [FieldOffset(0x790)] public ulong Unk_790;
    [FieldOffset(0xB90)] public ulong Unk_B90;
    [FieldOffset(0xF90)] public ulong Unk_F90;
    [FieldOffset(0x1390)] public nint Unk_1390;
    [FieldOffset(0x1398)] public ulong Unk_1398;
    [FieldOffset(0x13A0)] public ulong Unk_13A0;
    [FieldOffset(0x13A8)] public ulong Unk_13A8;
    [FieldOffset(0x13B0)] public ulong Unk_13B0;
    [FieldOffset(0x13B8)] public ulong Unk_13B8;
    [FieldOffset(0x13D0)] public ulong Unk_13D0;
    [FieldOffset(0x13D8)] public ulong Unk_13D8;
    [FieldOffset(0x13F0)] public ulong Unk_13F0;
    [FieldOffset(0x13F8)] public ulong Unk_13F8;
    [FieldOffset(0x1408)] public ulong Unk_1408;
    [FieldOffset(0x1410)] public ulong Unk_1410;
    [FieldOffset(0x1418)] public ulong Unk_1418;
    [FieldOffset(0x1428)] public ulong Unk_1428;
    [FieldOffset(0x1430)] public ulong Unk_1430;
    [FieldOffset(0x1438)] public ulong Unk_1438;
    [FieldOffset(0x1448)] public ulong Unk_1448;
    [FieldOffset(0x1450)] public ulong Unk_1450;
    [FieldOffset(0x1458)] public ulong Unk_1458;
}
