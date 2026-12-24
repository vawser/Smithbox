using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateInterface&lt;FD4::FD4TaskBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateInterface<FD4::FD4TaskBase>", Vtable = 0x29D75C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct FD4StepTemplateInterface_FD4TaskBase
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public byte Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x90)] public ulong Unk_90;
}
