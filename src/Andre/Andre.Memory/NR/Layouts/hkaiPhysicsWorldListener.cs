using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkaiPhysicsWorldListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiPhysicsWorldListener", Vtable = 0x2DBCD88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct hkaiPhysicsWorldListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsBridgeBase Base;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x39)]
    public byte Unk_39;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;
}
