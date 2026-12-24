using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXRenderingSystem</summary>
[GameClass("GXSR::GXRenderingSystem", Vtable = 0x3D1C900, Size = 0x53B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x53B0)]
public unsafe struct GXRenderingSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public GXDrawSceneManager* GXDrawSceneManager;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public GXSceneContext GXSceneContext;

    [FieldOffset(0x41C0)]
    public GXEnvironmentManager GXEnvironmentManager;

    [FieldOffset(0x4DD0)]
    public ulong Unk_4DD0;

    [FieldOffset(0x4DD8)]
    public ulong Unk_4DD8;

    [FieldOffset(0x4DE0)]
    public ulong Unk_4DE0;

    [FieldOffset(0x4DE8)]
    public GXRenderingSystem_4DE8* Unk_4DE8;

    [FieldOffset(0x4DF0)]
    public GXRenderingSystem_4DF0* Unk_4DF0;

    [FieldOffset(0x4DF8)]
    public GXRendererResourceManager* GXRendererResourceManager;

    [FieldOffset(0x4E00)]
    public GXRenderingSystem_4E00* Unk_4E00;

    [FieldOffset(0x4E08)]
    public GXRenderingSystem_4E08* Unk_4E08;

    [FieldOffset(0x4E10)]
    public ulong Unk_4E10;

    [FieldOffset(0x4E1A)]
    public byte Unk_4E1A;

    [FieldOffset(0x4E20)]
    public uint Unk_4E20;

    [FieldOffset(0x4E24)]
    public uint Unk_4E24;

    [FieldOffset(0x4E29)]
    public byte Unk_4E29;

    [FieldOffset(0x4E2A)]
    public byte Unk_4E2A;

    [FieldOffset(0x4E34)]
    public ulong Unk_4E34;

    [FieldOffset(0x4E70)]
    public float Unk_4E70;

    [FieldOffset(0x4E90)]
    public uint Unk_4E90;

    [FieldOffset(0x4EA0)]
    public ulong Unk_4EA0;

    [FieldOffset(0x5298)]
    public ulong Unk_5298;

    [FieldOffset(0x52A0)]
    public ulong Unk_52A0;

    [FieldOffset(0x52A8)]
    public ulong Unk_52A8;

    [FieldOffset(0x52B0)]
    public ulong Unk_52B0;

    [FieldOffset(0x52B8)]
    public ulong Unk_52B8;

    [FieldOffset(0x52C0)]
    public ulong Unk_52C0;

    [FieldOffset(0x52C8)]
    public ulong Unk_52C8;

    [FieldOffset(0x52D0)]
    public ulong Unk_52D0;

    [FieldOffset(0x52D8)]
    public ulong Unk_52D8;

    [FieldOffset(0x52E0)]
    public ulong Unk_52E0;

    [FieldOffset(0x52E8)]
    public GXRenderingSystem_52E8* Unk_52E8;

    [FieldOffset(0x52F0)]
    public uint Unk_52F0;

    [FieldOffset(0x52F4)]
    public uint Unk_52F4;

    [FieldOffset(0x52F8)]
    public uint Unk_52F8;

    [FieldOffset(0x52FC)]
    public uint Unk_52FC;

    [FieldOffset(0x5300)]
    public uint Unk_5300;

    [FieldOffset(0x5304)]
    public uint Unk_5304;

    [FieldOffset(0x5308)]
    public uint Unk_5308;

    [FieldOffset(0x530C)]
    public uint Unk_530C;

    [FieldOffset(0x5310)]
    public uint Unk_5310;

    [FieldOffset(0x5314)]
    public uint Unk_5314;

    [FieldOffset(0x5318)]
    public uint Unk_5318;

    [FieldOffset(0x531C)]
    public uint Unk_531C;

    [FieldOffset(0x5320)]
    public uint Unk_5320;

    [FieldOffset(0x5324)]
    public uint Unk_5324;

    [FieldOffset(0x5328)]
    public uint Unk_5328;

    [FieldOffset(0x532C)]
    public uint Unk_532C;

    [FieldOffset(0x5330)]
    public uint Unk_5330;

    [FieldOffset(0x5334)]
    public uint Unk_5334;

    [FieldOffset(0x5338)]
    public uint Unk_5338;

    [FieldOffset(0x533C)]
    public uint Unk_533C;

    [FieldOffset(0x5340)]
    public uint Unk_5340;

    [FieldOffset(0x5344)]
    public uint Unk_5344;

    [FieldOffset(0x5348)]
    public uint Unk_5348;

    [FieldOffset(0x534C)]
    public uint Unk_534C;

    [FieldOffset(0x5350)]
    public byte Unk_5350;

    [FieldOffset(0x5358)]
    public nint Unk_5358;

    [FieldOffset(0x5360)]
    public GXRenderingSystem_5360* Unk_5360;

    [FieldOffset(0x5368)]
    public GXRenderingSystem_5368* Unk_5368;
}
