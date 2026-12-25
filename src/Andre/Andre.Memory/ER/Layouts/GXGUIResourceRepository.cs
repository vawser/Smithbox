using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXUT::GXGUIResourceRepository</summary>
[GameClass("GXUT::GXGUIResourceRepository", Vtable = 0x2F1F1D8, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct GXGUIResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1E9F0E0; tested for 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1AF1D90; tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1AF1CA0; tested for 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1AF1BD0; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1E95980; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1E95980; address passed as rcx to 2520290.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;
}
