using StudioCore.Utilities;
using System;
using System.Drawing;
using System.Numerics;

namespace StudioCore.Renderer;

/// <summary>
/// A unit cone of light: its apex at the origin, opening along +Z (the axis lights shine along) to a base ring of
/// radius 1 at Z = 1. A light's proxy scales it to its range and cone widths, see
/// <see cref="DebugPrimitiveRenderableProxy.LocalShape"/>.
/// </summary>
public class DbgPrimWireLightCone : DbgPrimWire
{
    public DbgPrimWireLightCone(Color color, int numSegments = 24, int numSpokes = 8)
    {
        NameColor = color;

        // Base ring, middle ring, spokes and the axis line; 2 vertices and 2 indices per line
        var lineCount = numSegments * 2 + numSpokes + 1;
        ReserveGeometry(lineCount * 2, lineCount * 2);

        Vector3 RingPoint(int i, float z)
        {
            var angle = 1.0f * i / numSegments * Utils.Pi * 2.0f;
            return new Vector3((float)Math.Cos(angle) * z, (float)Math.Sin(angle) * z, z);
        }

        for (var i = 0; i < numSegments; i++)
        {
            var next = (i + 1) % numSegments;

            AddLine(RingPoint(i, 1.0f), RingPoint(next, 1.0f), color);
            AddLine(RingPoint(i, 0.5f), RingPoint(next, 0.5f), color);
        }

        for (var i = 0; i < numSpokes; i++)
        {
            AddLine(Vector3.Zero, RingPoint(i * numSegments / numSpokes, 1.0f), color);
        }

        // The direction the light shines in
        AddLine(Vector3.Zero, Vector3.UnitZ, color);

        SceneRenderer.AddBackgroundUploadTask((d, cl) =>
        {
            UpdatePerFrameResources(d, cl, null);
        });
    }
}
