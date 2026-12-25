using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSPT::GXSpeedTreeInstanceHandler</summary>
[GameClass("GXSPT::GXSpeedTreeInstanceHandler", Vtable = 0x307FFE8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXSpeedTreeInstanceHandler
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The renderer the handler belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("1DBDAB0 stores the SpeedTree renderer that makes this handler")]
    public GXSpeedTreeRenderer* Renderer;

    [FieldOffset(0x18)]
    [Source("1DBDAB0 stores the address of the renderer's five ConstantBuffers; 1DBF2D0 picks one that fits up to 2, 4, 16, 64 or 240 instances")]
    public nint InstanceConstantBuffers;

    /// <summary>Values of the tree drawn now.</summary>
    [FieldOffset(0x20)]
    [Source("1DBDAB0 copies it from the renderer; 1DBEB30 fills it and binds it for the vertex and pixel shaders")]
    public nint TreeConstantBuffer;

    /// <summary>Not named yet. Seen: set to 0.15f.</summary>
    [FieldOffset(0x28)]
    public float Unk_28;

    /// <summary>Not named yet. Seen: set to 0.65f.</summary>
    [FieldOffset(0x2C)]
    public float Unk_2C;

    /// <summary>Not named yet. Seen: set to 0.1f.</summary>
    [FieldOffset(0x30)]
    public float Unk_30;

    /// <summary>Not named yet. Seen: set to 0.1f.</summary>
    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x48)]
    public ushort Unk_48;

    /// <summary>Not named yet. Seen: used in mulss with GXSPT::GXSpeedTreeInstanceHandler+5C.</summary>
    [FieldOffset(0x4C)]
    public float Unk_4C;

    /// <summary>Not named yet. Seen: used in mulss with GXSPT::GXSpeedTreeInstanceHandler+5C.</summary>
    [FieldOffset(0x50)]
    public float Unk_50;

    /// <summary>Not named yet. Seen: used in mulss with GXSPT::GXSpeedTreeInstanceHandler+5C.</summary>
    [FieldOffset(0x54)]
    public float Unk_54;

    /// <summary>Not named yet. Seen: used in mulss with GXSPT::GXSpeedTreeInstanceHandler+5C.</summary>
    [FieldOffset(0x58)]
    public float Unk_58;

    /// <summary>Not named yet. Seen: mulss GXSPT::GXSpeedTreeInstanceHandler+58; mulss GXSPT::GXSpeedTreeInstanceHandler+4C; mulss GXSPT::GXSpeedTreeInstanceHandler+50.</summary>
    [FieldOffset(0x5C)]
    public float Unk_5C;
}
