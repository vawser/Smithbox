using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrGrassHitModule</summary>
[GameClass("CS::CSChrGrassHitModule", Vtable = 0x2A3CA48, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrGrassHitModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x30)] public ulong Unk_30;
}
