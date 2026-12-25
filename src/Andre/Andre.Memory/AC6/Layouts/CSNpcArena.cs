using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSNpcArena. Its size isn't known: the struct ends at the last field found. Runs the arena matches against computer pilots.</summary>
[GameClass("CSNpcArena")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct CSNpcArena
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Opponents of the match.</summary>
    [FieldOffset(0x8)]
    [Source("A5D170 and A5D1F0 walk it; 24 bytes each")]
    public nint OpponentsBegin;

    [FieldOffset(0x10)]
    [Source("vector end")]
    public nint OpponentsEnd;

    [FieldOffset(0x18)]
    [Source("vector end of the allocated memory")]
    public nint OpponentsCapacityEnd;

    /// <summary>The match that is running, null when there is none.</summary>
    [FieldOffset(0x20)]
    [Source("A5D700 updates it each frame; its code reads ArenaParam and NpcArenaGameEffectParam")]
    public nint Match;

    /// <summary>Mission in which the arena match takes place.</summary>
    [FieldOffset(0x28)]
    [Source("A5D270 compares it with the mission that is running")]
    public int MissionId;

    /// <summary>Not named yet. Seen: returned by AF8920.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Not named yet. Seen: copied to another object; set to 0; set to 1.</summary>
    [FieldOffset(0x38)]
    public byte Unk_38;
}
