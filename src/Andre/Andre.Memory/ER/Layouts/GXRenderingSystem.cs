using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXRenderingSystem</summary>
[GameClass("GXSR::GXRenderingSystem", Vtable = 0x2F10500, Size = 0x13A80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13A80)]
public unsafe struct GXRenderingSystem
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)] public nint GXSystemMessageListener;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public GXDrawSceneManager* GXDrawSceneManager;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public GXSceneContext GXSceneContext;
    [FieldOffset(0xC500)] public GXEnvironmentManager GXEnvironmentManager;
    [FieldOffset(0xCF50)] public uint Unk_CF50;
    [FieldOffset(0xD400)] public ulong Unk_D400;
    [FieldOffset(0xD408)] public ulong Unk_D408;
    [FieldOffset(0xD410)] public GXRenderingSystem_D410* Unk_D410;
    [FieldOffset(0xD418)] public GXRenderingSystem_D418* Unk_D418;
    [FieldOffset(0xD420)] public GXRendererResourceManager* GXRendererResourceManager;
    [FieldOffset(0xD428)] public GXRenderingSystem_D428* Unk_D428;
    [FieldOffset(0xD430)] public GXRenderingSystem_D430* Unk_D430;
    [FieldOffset(0xD440)] public uint Unk_D440;
    [FieldOffset(0xD446)] public byte Unk_D446;
    [FieldOffset(0xD47C)] public uint Unk_D47C;
    [FieldOffset(0xD480)] public float Unk_D480;
    [FieldOffset(0xD4D4)] public uint Unk_D4D4;
    [FieldOffset(0xD4EC)] public uint Unk_D4EC;
    [FieldOffset(0xD4F0)] public Vector4 Unk_D4F0;
    [FieldOffset(0x13978)] public ulong Unk_13978;
    [FieldOffset(0x13980)] public ulong Unk_13980;
    [FieldOffset(0x13988)] public ulong Unk_13988;
    [FieldOffset(0x13990)] public ulong Unk_13990;
    [FieldOffset(0x13998)] public ulong Unk_13998;
    [FieldOffset(0x139A0)] public ulong Unk_139A0;
    [FieldOffset(0x139A8)] public ulong Unk_139A8;
    [FieldOffset(0x139B0)] public ulong Unk_139B0;
    [FieldOffset(0x139B8)] public ulong Unk_139B8;
    [FieldOffset(0x139C0)] public ulong Unk_139C0;
    [FieldOffset(0x139C8)] public ulong Unk_139C8;
    [FieldOffset(0x139D0)] public GXRenderingSystem_139D0* Unk_139D0;
    [FieldOffset(0x139D8)] public GXSLODDataMaker* GXSLODDataMaker;
    [FieldOffset(0x13A18)] public Vector4 Unk_13A18;
    [FieldOffset(0x13A28)] public Vector4 Unk_13A28;
    [FieldOffset(0x13A38)] public Vector4 Unk_13A38;
    [FieldOffset(0x13A48)] public uint Unk_13A48;
    [FieldOffset(0x13A4C)] public uint Unk_13A4C;
    [FieldOffset(0x13A50)] public byte Unk_13A50;
    [FieldOffset(0x13A58)] public nint Unk_13A58;
    [FieldOffset(0x13A60)] public GXRenderingSystem_13A60* Unk_13A60;
    [FieldOffset(0x13A68)] public GXRenderingSystem_13A68* Unk_13A68;
    [FieldOffset(0x13A70)] public nint Unk_13A70;
    [FieldOffset(0x13A7E)] public byte Unk_13A7E;
}
