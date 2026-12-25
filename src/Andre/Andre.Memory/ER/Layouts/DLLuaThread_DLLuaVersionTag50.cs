using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLU::DLLuaThread&lt;DLLU::DLLuaVersionTag50&gt;. One Lua thread or the main state, as the scripts use it</summary>
[GameClass("DLLU::DLLuaThread<DLLU::DLLuaVersionTag50>", Vtable = 0x30EC3B0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLLuaThread_DLLuaVersionTag50
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The state this thread belongs to</summary>
    [FieldOffset(0x8)]
    [Source("20198B0 reads the state and the compile function from it at the places DLLuaDetail keeps them")]
    public DLLuaDetail_DLLuaVersionTag50* Detail;

    /// <summary>The Lua state of this thread</summary>
    [FieldOffset(0x10)]
    [Source("20246B0 and 201D6E0 pass it to every Lua call")]
    public nint LuaState;
}
