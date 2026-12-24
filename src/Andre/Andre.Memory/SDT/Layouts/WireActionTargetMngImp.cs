using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WireActionTargetMngImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::WireActionTargetMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x144)]
public unsafe struct WireActionTargetMngImp
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x9C)]
    public float Unk_9C;

    [FieldOffset(0xA0)]
    public float Unk_A0;

    [FieldOffset(0xA4)]
    public float Unk_A4;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WireActionTargetMngImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint EzUpdateTask_SprjEzRabbitTask_WireActionTargetMngImp;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x13A)]
    public byte Unk_13A;

    [FieldOffset(0x13C)]
    public float Unk_13C;

    [FieldOffset(0x140)]
    public float Unk_140;
}
