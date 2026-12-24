using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrCtrl points to at 0x308. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrCtrl+308")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct ChrCtrl_308
{
    [FieldOffset(0x0)] public ulong Unk_0;
}
