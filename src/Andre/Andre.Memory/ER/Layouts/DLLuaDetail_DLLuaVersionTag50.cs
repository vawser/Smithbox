using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;. One Lua 5.0 state and what is needed to run it</summary>
[GameClass("DLLU::DLLuaDetail<DLLU::DLLuaVersionTag50>", Vtable = 0x30EC3F0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct DLLuaDetail_DLLuaVersionTag50
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator of the state<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 20170F0 stores its argument; destructor 2018560 frees the owned objects through it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); set through 20170F0 to the result of 1EBD430, by 266E2C0 virtual FD4::ScriptLuaBase[8]; set to argument rcx.</summary>
    [FieldOffset(0x20)]
    public DLLuaDetail_DLLuaVersionTag50* Unk_20;

    /// <summary>The Lua state in use</summary>
    [FieldOffset(0x28)]
    [Source("constructor 20170F0 stores the state it uses; the Lua calls take it")]
    public nint LuaState;

    /// <summary>The Lua state made by this object</summary>
    [FieldOffset(0x30)]
    [Source("202A480 makes it; destructor 2018560 closes it only if LuaState is the same")]
    public nint OwnedLuaState;

    /// <summary>Not named yet. Seen: points to an object: reads its +80 (UInt64); points to an object: reads its +48 (UInt64); add 50h.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Lock of the state</summary>
    [FieldOffset(0x50)]
    [Source("constructor 20170F0 builds it")]
    public DLPlainLightMutex Lock;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); passed as rdx to virtual 68 of DLKR::DLAllocator.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); passed as rcx to 20269C0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 5940A08; tested for 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Bit for each standard Lua library that is open</summary>
    [FieldOffset(0x9C)]
    [Source("2025080 opens the seven standard libraries by its bits")]
    public uint OpenedLibraries;

    /// <summary>Not named yet. Seen: passed as rdx to a function pointer; tested for 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
