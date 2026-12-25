using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MainTopViewModel</summary>
[GameClass("CS::MainTopViewModel", Vtable = 0x2AD7B18, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct MainTopViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to E7A9F0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
