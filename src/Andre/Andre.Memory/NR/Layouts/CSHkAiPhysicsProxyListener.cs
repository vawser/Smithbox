using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiPhysicsProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPhysicsProxyListener", Vtable = 0x2C99FC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiPhysicsProxyListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsWorldListener Base;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
