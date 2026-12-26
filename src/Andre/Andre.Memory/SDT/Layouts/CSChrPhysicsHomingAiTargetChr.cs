using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingAiTargetChr. Homes in on the character that the AI attacks</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingAiTargetChr", Vtable = 0x2A87A30, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrPhysicsHomingAiTargetChr
{
    [FieldOffset(0x0)]
    public CSChrPhysicsHomingTarget Base;

    /// <summary>Handle of the target</summary>
    [FieldOffset(0x10)]
    [Source("B32410 copies the AI's target handle into it; BB61B0 looks the character up")]
    public uint TargetHandle;
}
