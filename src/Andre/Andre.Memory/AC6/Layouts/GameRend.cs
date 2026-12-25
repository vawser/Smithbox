using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GameRend</summary>
[GameClass("CS::GameRend", Vtable = 0x38B3628, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct GameRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as r8 to A5B54E; passed as r8 to 2923280.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded CS::GameRend::GameRendCameraSet, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint GameRendCameraSet;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 8 of CS::CSPersCam; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 8 of CS::GameRend+140; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;
}
