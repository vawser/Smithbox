using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x42D60. It has no vtable, so the game doesn't tell its name. A target that one AI tells others about.</summary>
[GameClass("CS::CSWorldAiManagerImp+42D60", Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct SharedTarget
{
    /// <summary>Handle of the character that was seen.</summary>
    [FieldOffset(0x0)]
    [Source("5F6710 looks an entry up by it")]
    public long TargetHandle;

    [FieldOffset(0x8)]
    [Source("65FBF0 sets it when the memory time is over or the target is dead for long enough")]
    public bool HasEnded;

    /// <summary>How many AIs still wait to hear of the target after a delay.</summary>
    [FieldOffset(0xC)]
    [Source("debug text of 65CE70 prints it as being delayed; 65FBF0 keeps an ended entry until it is 0")]
    public int DelayingCount;

    /// <summary>Seconds until the target is forgotten.</summary>
    [FieldOffset(0x10)]
    [Source("debug text for the memory time; 65FBF0 ends the entry when it runs out")]
    public float MemoryTime;

    /// <summary>Seconds since the target was shared.</summary>
    [FieldOffset(0x14)]
    [Source("65FBF0 counts it up, the reach grows with it")]
    public float ElapsedTime;

    /// <summary>Seconds that the entry is still kept after the target died.</summary>
    [FieldOffset(0x18)]
    [Source("debug text of 65CE70 for the time kept after death; 65FBF0 counts it down while the target is dead and then ends the entry")]
    public float DeathHoldTime;

    /// <summary>Square of the largest distance from which other AIs hear of the target.</summary>
    [FieldOffset(0x220)]
    [Source("65FBF0 compares the squared distance with it")]
    public float MaxDistance2;

    /// <summary>How fast the news spreads, in metres per second.</summary>
    [FieldOffset(0x224)]
    [Source("65FBF0 multiplies it by ElapsedTime for the distance reached so far")]
    public float SpreadSpeed;
}
