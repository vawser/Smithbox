using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjClothModelIns</summary>
[GameClass("NS_SPRJ::SprjClothModelIns", Vtable = 0x2B81578, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct SprjClothModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public SprjClothState ClothState;

    /// <summary>Not named yet. Seen: set to a new object of 70h bytes; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x40)]
    public nint Unk_40;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjClothModelIns+90; set to a calculation with NS_SPRJ::PlayerIns+2150+20.</summary>
    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjClothModelIns+A0; set to a calculation with NS_SPRJ::PlayerIns+2150+20.</summary>
    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjClothModelIns+B0; set to a calculation with NS_SPRJ::PlayerIns+2150+20; passed as xmm0 to 10471E0.</summary>
    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjClothModelIns+C0; set to a calculation with NS_SPRJ::PlayerIns+2150+20; passed as xmm1 to 1044AE0.</summary>
    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    /// <summary>Not named yet. Seen: set to a pointer to DLUT::DLReferenceCountObject+0 (on NS_SPRJ::SprjFD4LocationHkaPoseImporter); compared with argument rdx; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask;

    [FieldOffset(0x148)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask_148;

    [FieldOffset(0x178)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask_178;

    [FieldOffset(0x1A8)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask_1A8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1D8)]
    public byte Unk_1D8;

    /// <summary>Not named yet. Seen: set to the result of 10D8100; compared with 0; passed as rdx to 10D7E30.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;
}
