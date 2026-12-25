using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSServerInterface. Its size isn't known: the struct ends at the last field found. Connection to the game server: login and the jobs that talk to it</summary>
[GameClass("CSServerInterface")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSServerInterface
{
    /// <summary>Client of the game server.</summary>
    [FieldOffset(0x0)]
    [Source("116E440 hands it to the login, 116EAF0 updates it, 116D000 sends requests with it")]
    public nint ServerClient;

    /// <summary>State of the login; 1 logged in, 3 not logged in.</summary>
    [FieldOffset(0x8)]
    [Source("116E950 answers logged in only at 1; the logout 116E9F0 sets 3")]
    public int LoginState;

    /// <summary>Collects and sends the play log.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 116EAF0 updates it (1178D80), which queues server requests; the map step 1271A30 and the event command code A713D0 report to it")]
    public nint PlayLogSender;

    /// <summary>Sends the player's status to the server at intervals.</summary>
    [FieldOffset(0x18)]
    [Source("inferred: 116EAF0 updates it with the frame time; its update 1181AB0 also queues the cheat status with 116EC50")]
    public nint PlayerStatusSender;

    /// <summary>Logout that runs now, or null.</summary>
    [FieldOffset(0x20)]
    [Source("116E9F0 starts the logout here and starts only one at a time")]
    public nint LogoutJob;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D5AC10.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 5FF8DD7; address passed as rcx to D5B3A0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Seconds the current frame took.</summary>
    [FieldOffset(0x68)]
    [Source("116EAF0 stores its time step, 116FED0 adds it to the waiting time of a request")]
    public float FrameTime;

    /// <summary>True when the game may log in to the server.</summary>
    [FieldOffset(0x70)]
    [Source("inferred: the title screen step 5030C0 sets it by the start mode, the login job 11730F0 goes on to the server only while it is set")]
    public bool IsLoginEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 250510.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: passed as rdx to 250510; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: copied to CSServerInterface+6C.</summary>
    [FieldOffset(0xAC)]
    public uint Unk_AC;
}
