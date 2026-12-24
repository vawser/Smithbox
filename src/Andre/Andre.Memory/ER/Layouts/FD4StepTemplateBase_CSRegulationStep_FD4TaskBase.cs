using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSRegulationStep,FD4::FD4TaskBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSRegulationStep,FD4::FD4TaskBase>", Vtable = 0x2BDE810)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_CSRegulationStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public int Unk_4C;

    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x69)]
    public byte Unk_69;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xAC)]
    public uint Unk_AC;
}
