using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4StepTemplateBase&lt;NS_SPRJ::MenuPlayerRightMatchingAreaData,FD4::FD4TaskBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateBase<NS_SPRJ::MenuPlayerRightMatchingAreaData,FD4::FD4TaskBase>", Vtable = 0x2923338)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct FD4StepTemplateBase_MenuPlayerRightMatchingAreaData_FD4TaskBase
{
    [FieldOffset(0x0)]
    public FD4StepTemplateInterface_FD4TaskBase Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB8)]
    public byte Unk_B8;

    [FieldOffset(0xBC)]
    public uint Unk_BC;
}
