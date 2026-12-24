using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiLua</summary>
[GameClass("CS::CSAiLua", Vtable = 0x2A26F68, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSAiLua
{
    [FieldOffset(0x0)] public ScriptLuaBase Base;
    [FieldOffset(0xC8)] public float Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public byte Unk_D8;
}
