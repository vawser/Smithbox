using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::ChrCtrl points to at 0x60. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrCtrl+60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct ChrCtrl_60
{
    /// <summary>Not named yet. Seen: set to the result of 5AB494E; passed as rcx to 3A9190; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;
}
