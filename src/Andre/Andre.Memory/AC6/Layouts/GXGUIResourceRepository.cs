using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXUT::GXGUIResourceRepository</summary>
[GameClass("GXUT::GXGUIResourceRepository", Vtable = 0x3E66F98, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct GXGUIResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 28EEC10; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    [Source("241DBF0 releases six with 2418680, the function that 236CEE0 uses for the blend states made by 23A93A0")]
    public fixed ulong BlendStates[6];

    [FieldOffset(0x58)]
    [Source("241DBF0 releases it with 247A9B0, the function that 236CEE0 uses for the states made by 23A9660")]
    public nint DepthStencilState;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 247A8E0; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 28F8F80; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; address passed as rcx to 306E660; passed as rcx to 28F8F80.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0xF0)]
    [Source("241DBF0 releases three from here on with 2418B00, the function that 236CEE0 uses for the layout made by 24189D0")]
    public nint InputLayout0;

    [FieldOffset(0xF8)]
    [Source("released with InputLayout0 by 241DBF0")]
    public nint InputLayout1;

    [FieldOffset(0x100)]
    [Source("released with InputLayout0 by 241DBF0")]
    public nint InputLayout2;
}
