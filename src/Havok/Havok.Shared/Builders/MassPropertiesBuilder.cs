#nullable disable
using System;
using System.Numerics;

namespace Havok.Builders;

/// <summary>
/// An hknp shape's mass properties (hknpShapeMassProperties, compressed), from its geometry, in no class set: the
/// class-set builders copy the result into their own classes. Moved from the port (Collision Shape Types Plan.md P1).
/// </summary>
public static class MassPropertiesBuilder
{
    /// <summary>
    /// ER stores the moments 1.5 times the solid's (Havok's MassConfig inertia factor): PortHarness masscheck, 294 ER
    /// polytopes and boxes, ratio 1.5 at the median, centres and volumes equal.
    /// </summary>
    public const float DefaultInertiaFactor = 1.5f;

    /// <summary>The ER mass properties key (hkRefCountedProperties entry key of hknpShapeMassProperties, aeg099_200).</summary>
    public const ushort MassPropertiesKey = 0xF100;

    /// <summary>The compressed fields: centre and moments as packed vectors, the axes as four packed unit shorts.</summary>
    public sealed record Packed(float Mass, float Volume, short[] CenterOfMass, short[] Inertia, short[] MajorAxisSpace);

    /// <summary>A hull's mass properties for this mass, or null when it has no volume.</summary>
    public static Packed FromHull(ConvexHullBuilder.Hull hull, float mass, float inertiaFactor = DefaultInertiaFactor)
    {
        var (volume, centre, inertia) = ConvexHullBuilder.Mass(hull, mass);
        if (!(volume > 0)) return null;
        var (moments, axes) = ConvexHullBuilder.Principal(inertia);
        return Pack(mass, volume, centre, moments * inertiaFactor, axes);
    }

    /// <summary>A solid sphere's mass properties for this mass, or null when it has no volume.</summary>
    public static Packed FromSphere(Vector3 centre, float radius, float mass, float inertiaFactor = DefaultInertiaFactor)
    {
        var volume = 4f / 3 * MathF.PI * radius * radius * radius;
        if (!(volume > 0)) return null;
        return Pack(mass, volume, centre, new Vector3(0.4f * mass * radius * radius) * inertiaFactor, Quaternion.Identity);
    }

    /// <summary>
    /// Principal moments, the axes' rotation (hkPackedUnitVector: 0x8000 + 30000 x component, read from aeg099_200),
    /// the centre of mass, volume and mass.
    /// </summary>
    public static Packed Pack(float mass, float volume, Vector3 centre, Vector3 moments, Quaternion axes)
    {
        var centreValues = new short[4];
        var inertiaValues = new short[4];
        PackVector3(centreValues, centre);
        PackVector3(inertiaValues, moments);
        float[] q = [axes.X, axes.Y, axes.Z, axes.W];
        var axisValues = new short[4];
        for (int i = 0; i < 4; i++)
            axisValues[i] = unchecked((short)(ushort)Math.Clamp((int)MathF.Round(q[i] * 30000) + 0x8000, 0, 0xFFFF));
        return new Packed(mass, volume, centreValues, inertiaValues, axisValues);
    }

    /// <summary>
    /// A vector as an hkPackedVector3: three shorts scaled by a power of two, the fourth the high half of the float
    /// 2^(e - 16). The smallest power of two e with max / 2^e ≤ 32767 (0.409 → 2^-16, as the game's files have it).
    /// </summary>
    public static void PackVector3(short[] values, Vector3 v)
    {
        var max = MathF.Max(MathF.Abs(v.X), MathF.Max(MathF.Abs(v.Y), MathF.Abs(v.Z)));
        if (max == 0 || !float.IsFinite(max))
        {
            values[0] = values[1] = values[2] = 0;
            return;
        }

        var e = (int)MathF.Ceiling(MathF.Log2(max / 32767f));
        while (max / MathF.Pow(2, e) > 32767f) e++;
        var step = MathF.Pow(2, e);

        // Short 3 is the high half of 2^(e - 16): sign 0, exponent e - 16 + 127, mantissa 0
        values[3] = (short)((e - 16 + 127) << 7);
        values[0] = (short)Math.Clamp(MathF.Round(v.X / step), short.MinValue, short.MaxValue);
        values[1] = (short)Math.Clamp(MathF.Round(v.Y / step), short.MinValue, short.MaxValue);
        values[2] = (short)Math.Clamp(MathF.Round(v.Z / step), short.MinValue, short.MaxValue);
    }
}
