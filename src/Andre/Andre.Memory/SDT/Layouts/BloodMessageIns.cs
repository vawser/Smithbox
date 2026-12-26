using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::BloodMessageIns. A message on the ground</summary>
[GameClass("NS_SPRJ::BloodMessageIns", Vtable = 0x29AD708, Size = 0x4B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4B0)]
public unsafe struct BloodMessageIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Entry of the message in the database; null for a message of the map.</summary>
    [FieldOffset(0x10)]
    [Source("759890 gets it from the message database; 758870 sets a bit in it; debug text 758F40 reads its map")]
    public nint DbEntry;

    /// <summary>Map the message lies in.</summary>
    [FieldOffset(0x18)]
    [Source("75A1C0 and 7599F0 pass the map of the message; 758F40 prints its name")]
    public int MapId;

    /// <summary>Position of the message.</summary>
    [FieldOffset(0x1C)]
    [Source("758C40 measures the distance to the player with it")]
    public fixed float Position[3];

    /// <summary>Rotation about the vertical axis, in radians.</summary>
    [FieldOffset(0x28)]
    [Source("7599F0 takes it from the rotation of the map point")]
    public float RotationY;

    /// <summary>First sentence of the message.</summary>
    [FieldOffset(0x2C)]
    [Source("debug text 758F40 prints it as msg")]
    public short MessageTemplateId;

    /// <summary>Slot of the message.</summary>
    [FieldOffset(0x2E)]
    [Source("debug text 758F40 reads one byte and prints it as slot")]
    public byte SlotId;

    /// <summary>Word put into the first sentence.</summary>
    [FieldOffset(0x30)]
    [Source("debug text 758F40 prints it as ins")]
    public short InsertedWordId;

    /// <summary>Second sentence of the message.</summary>
    [FieldOffset(0x34)]
    [Source("debug text 758F40 prints it as msg2")]
    public short SecondTemplateId;

    /// <summary>Word put into the second sentence.</summary>
    [FieldOffset(0x36)]
    [Source("debug text 758F40 prints it as ins2")]
    public short SecondInsertedWordId;

    /// <summary>ID of the message.</summary>
    [FieldOffset(0x48)]
    [Source("759C50 looks for the message to free with it")]
    public ulong MessageId;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x60)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    /// <summary>Next message of the list; null for the last.</summary>
    [FieldOffset(0x4A0)]
    [Source("759890 sets it when it adds a message at the end")]
    public BloodMessageIns* Next;
}
