using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuJob. Base of the jobs a menu runs</summary>
[GameClass("CS::MenuJob", Vtable = 0x2AAD7F0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MenuJob
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
