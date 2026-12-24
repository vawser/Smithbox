using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiWorld</summary>
[GameClass("CS::CSHkAiWorld", Vtable = 0x2B87D28, Size = 0x290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct CSHkAiWorld
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x38)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_38;
    [FieldOffset(0x60)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x88)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_88;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public uint Unk_138;
    [FieldOffset(0x13C)] public uint Unk_13C;
    [FieldOffset(0x140)] public ulong Unk_140;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x150)] public nint DLPlainLightMutex;
    [FieldOffset(0x190)] public Vector4 Unk_190;
    [FieldOffset(0x1A0)] public Vector4 Unk_1A0;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x1B0)] public nint DLPlainLightMutex_1B0;
    [FieldOffset(0x1E1)] public byte Unk_1E1;
    [FieldOffset(0x1E2)] public byte Unk_1E2;

    /// <summary>vtable of an embedded CS::CSChrCostModifier, whose own fields aren't traced</summary>
    [FieldOffset(0x200)] public nint ChrCostModifier;

    /// <summary>vtable of an embedded CS::CSChrCostModifier_STPLosSpecial, whose own fields aren't traced</summary>
    [FieldOffset(0x248)] public nint ChrCostModifier_STPLosSpecial;
}
