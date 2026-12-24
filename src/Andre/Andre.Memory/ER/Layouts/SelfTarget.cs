using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiThink::SelfTarget. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSAiThink::SelfTarget", Vtable = 0x2A05390)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SelfTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("2C62F0 stores ChrIns+10 of the character")]
    public nint TargetCharacter;
}
