using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrCtrl points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrCtrl+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1318)]
public unsafe struct ChrCtrl_20
{
    /// <summary>Not named yet. Seen: passed as rcx to 9898C0; passed as rcx to 115B7F0; tested for 0.</summary>
    [FieldOffset(0x1310)]
    public ulong Unk_1310;
}
