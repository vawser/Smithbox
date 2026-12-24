using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4StepTemplateInterface&lt;FD4::FD4TaskBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateInterface<FD4::FD4TaskBase>", Vtable = 0x27697E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FD4StepTemplateInterface_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;
}
