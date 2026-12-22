using System;
using System.Collections.Generic;
using System.Linq;

namespace SoulsFormats
{
    public partial class FLVER2
    {
        /// <summary>
        /// Determines which properties of a vertex are read and written, and in what order and format.
        /// </summary>
        public class BufferLayout : List<FLVER.LayoutMember>
        {
            /// <summary>
            /// The total size of all ValueTypes in this layout. Accounts for Speedtree members which do NOT add to this size.
            /// </summary>
            public int Size => this.Sum(member => member.SpecialModifier == -32768 ? 0 : member.Size);

            /// <summary>
            /// Creates a new empty BufferLayout.
            /// </summary>
            public BufferLayout() : base() { }

            internal BufferLayout(BinaryReaderEx br, bool isSpeedTree) : base()
            {
                int memberCount = br.ReadInt32();
                br.AssertInt32(0);
                br.AssertInt32(0);
                int memberOffset = br.ReadInt32();

                br.StepIn(memberOffset);
                {
                    int structOffset = 0;
                    Capacity = memberCount;
                    for (int i = 0; i < memberCount; i++)
                    {
                        var member = new FLVER.LayoutMember(br, structOffset, isSpeedTree);
                        structOffset += member.Size;
                        Add(member);
                    }
                }
                br.StepOut();
            }

            internal void Write(BinaryWriterEx bw, int index)
            {
                bw.WriteInt32(Count);
                bw.WriteInt32(0);
                bw.WriteInt32(0);
                bw.ReserveInt32($"VertexStructLayout{index}");
            }

            internal void WriteMembers(BinaryWriterEx bw, int index, bool isSpeedTree)
            {
                bw.FillInt32($"VertexStructLayout{index}", (int)bw.Position);
                int structOffset = 0;
                foreach (FLVER.LayoutMember member in this)
                {
                    member.Write(bw, structOffset, isSpeedTree);
                    structOffset += member.Size;
                }
            }

            /// <summary>
            /// In Dark Souls (Remastered) a layout may not fit the vertices of a mesh: it lists a tangent the vertices don't have, or leaves out
            /// ones they do have. Returns a layout for vertices of the given size, or null if that isn't the reason. This layout is
            /// left as it is, since other meshes of the model may use it with vertices that do fit.
            /// </summary>
            internal BufferLayout FitDarkSoulsVertexSize(int vertexSize)
            {
                var fitted = new BufferLayout();
                fitted.AddRange(this.Select(member => new FLVER.LayoutMember(member)));

                if (vertexSize < Size)
                {
                    int tangent = fitted.FindIndex(member => member.Semantic == FLVER.LayoutSemantic.Tangent);
                    if (tangent != -1)
                        fitted.RemoveAt(tangent);
                }
                else if (vertexSize - Size <= 28)
                {
                    // Usually one. The vertices of three meshes in m0001B1A18 have seven more, most of them with the same value everywhere.
                    int normal = fitted.FindLastIndex(member => member.Semantic == FLVER.LayoutSemantic.Normal);
                    if (normal != -1)
                    {
                        while (fitted.Size < vertexSize)
                            fitted.Insert(normal + 1, new FLVER.LayoutMember(FLVER.LayoutType.UByte4Norm, FLVER.LayoutSemantic.Tangent));

                        int index = 0;
                        foreach (var member in fitted.Where(member => member.Semantic == FLVER.LayoutSemantic.Tangent))
                            member.Index = index++;
                    }
                }

                return fitted.Size == vertexSize ? fitted : null;
            }

            internal bool HasSameMembers(BufferLayout other)
                => Count == other.Count && this.Zip(other).All(pair => pair.First.Type == pair.Second.Type
                    && pair.First.Semantic == pair.Second.Semantic && pair.First.Index == pair.Second.Index
                    && pair.First.Stream == pair.Second.Stream && pair.First.SpecialModifier == pair.Second.SpecialModifier);
        }
    }
}
