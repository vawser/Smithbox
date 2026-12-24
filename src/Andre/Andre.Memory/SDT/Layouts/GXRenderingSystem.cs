using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXRenderingSystem</summary>
[GameClass("GXSR::GXRenderingSystem", Vtable = 0x323CF00, Size = 0x12670)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12670)]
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

    [FieldOffset(0x11330)]
    public GXEnvironmentManager GXEnvironmentManager;

    [FieldOffset(0x11BA0)]
    public uint Unk_11BA0;

    [FieldOffset(0x12050)]
    public ulong Unk_12050;

    [FieldOffset(0x12058)]
    public ulong Unk_12058;

    [FieldOffset(0x12060)]
    public GXRenderingSystem_12060* Unk_12060;

    [FieldOffset(0x12068)]
    public nint Unk_12068;

    [FieldOffset(0x12070)]
    public GXRendererResourceManager* GXRendererResourceManager;

    [FieldOffset(0x12078)]
    public GXRenderingSystem_12078* Unk_12078;

    [FieldOffset(0x12080)]
    public GXRenderingSystem_12080* Unk_12080;

    [FieldOffset(0x12090)]
    public uint Unk_12090;

    [FieldOffset(0x12095)]
    public byte Unk_12095;

    [FieldOffset(0x12096)]
    public byte Unk_12096;

    [FieldOffset(0x1209C)]
    public float Unk_1209C;

    [FieldOffset(0x120A4)]
    public ulong Unk_120A4;

    [FieldOffset(0x120B0)]
    public float Unk_120B0;

    [FieldOffset(0x120B4)]
    public float Unk_120B4;

    [FieldOffset(0x120B8)]
    public float Unk_120B8;

    [FieldOffset(0x1210C)]
    public uint Unk_1210C;

    [FieldOffset(0x12124)]
    public uint Unk_12124;

    [FieldOffset(0x12128)]
    public uint Unk_12128;

    [FieldOffset(0x12548)]
    public ulong Unk_12548;

    [FieldOffset(0x12550)]
    public ulong Unk_12550;

    [FieldOffset(0x12558)]
    public ulong Unk_12558;

    [FieldOffset(0x12560)]
    public ulong Unk_12560;

    [FieldOffset(0x12568)]
    public ulong Unk_12568;

    [FieldOffset(0x12570)]
    public ulong Unk_12570;

    [FieldOffset(0x12578)]
    public ulong Unk_12578;

    [FieldOffset(0x12580)]
    public ulong Unk_12580;

    [FieldOffset(0x12588)]
    public ulong Unk_12588;

    [FieldOffset(0x12590)]
    public ulong Unk_12590;

    [FieldOffset(0x12598)]
    public GXRenderingSystem_12598* Unk_12598;

    [FieldOffset(0x125A0)]
    public GXSLODDataMaker* GXSLODDataMaker;

    [FieldOffset(0x125DC)]
    public Vector4 Unk_125DC;

    [FieldOffset(0x125EC)]
    public Vector4 Unk_125EC;

    [FieldOffset(0x125FC)]
    public Vector4 Unk_125FC;

    [FieldOffset(0x1260C)]
    public uint Unk_1260C;

    [FieldOffset(0x12610)]
    public byte Unk_12610;

    [FieldOffset(0x12618)]
    public nint Unk_12618;

    [FieldOffset(0x12620)]
    public GXRenderingSystem_12620* Unk_12620;

    [FieldOffset(0x12628)]
    public GXRenderingSystem_12628* Unk_12628;
}
