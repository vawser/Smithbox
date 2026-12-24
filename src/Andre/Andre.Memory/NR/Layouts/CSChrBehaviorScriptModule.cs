using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorScriptModule</summary>
[GameClass("CS::CSChrBehaviorScriptModule", Vtable = 0x2C10068, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrBehaviorScriptModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
