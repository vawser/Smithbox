using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::ChrCtrl points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrCtrl+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1610)]
public unsafe struct ChrCtrl_20
{
    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 616F6D2; tested for 0.</summary>
    [FieldOffset(0x1608)]
    public ulong Unk_1608;
}
