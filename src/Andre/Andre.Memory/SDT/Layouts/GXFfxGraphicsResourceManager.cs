using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXFFX::GXFfxGraphicsResourceManager</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager", Vtable = 0x3272550, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 56A5C0; set through 455E20 to global3F3B400+0, by 433F20 virtual GXFFX::GXFfxAdapter[40]; set to argument rdx.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: returned by 56AAF0 virtual GXFFX::GXFfxGraphicsResourceManager[48]; set to argument rdx; set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: set to the result of 56A5C0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: returned by 56AB10 virtual GXFFX::GXFfxGraphicsResourceManager[58]; address passed as r9 to 56A5C0; set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: returned by 56AB30 virtual GXFFX::GXFfxGraphicsResourceManager[68]; set to 0.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: returned by 56AB50 virtual GXFFX::GXFfxGraphicsResourceManager[78]; set to 0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    [Source("constructor 455E20 stores its third argument; frees the members at 158 and 160 (456020)")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; points to an object: reads its +10 (UInt64); passed as rcx to 47BC90.</summary>
    [FieldOffset(0x158)]
    public GXFfxGraphicsResourceManager_158* Unk_158;

    /// <summary>Not named yet. Seen: passed as rcx to 47C670; passed as rcx to 47C3E0; passed as rcx to 47C9E0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Shaders of the effects.</summary>
    [FieldOffset(0x168)]
    [Source("3ED2A0 stores what it makes with 44DC10 from the effect shader container")]
    public nint ShaderSet;

    /// <summary>Models used by effects.</summary>
    [FieldOffset(0x170)]
    [Source("3ED340 stores it")]
    public SprjFfxFlverContainer* FlverContainer;

    [FieldOffset(0x178)]
    [Source("constructor 455E20 stores its second argument, for which 433F20 passes the graphics device")]
    public nint Device;

    /// <summary>Scene control the manager belongs to.</summary>
    [FieldOffset(0x180)]
    [Source("constructor 455E20 stores its fourth argument, for which 433F20 passes the adapter's scene control")]
    public GXFfxSceneCtrl* SceneControl;
}
