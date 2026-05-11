using System;
using System.Collections.Generic;
using System.Text;
using DOESUE.Math;

namespace DOESUE.Core
{
    public class SpatialGrid
    {
        public static readonly IntVector3[] NeighbourOffset =
        {
            new IntVector3(1, 0, 0),
            new IntVector3(-1, 0, 0),
            new IntVector3(0, 1, 0),
            new IntVector3(0, -1, 0),
            new IntVector3(0, 0, 1),
            new IntVector3(0, 0, -1)
        };
        public IEnumerable<IntVector3> GetNeighbours(IntVector3 pos)
        {
            foreach (var offset in NeighbourOffset)
            {
                yield return pos + offset;
            }
        }

        public IEnumerable<IntVector3> GetCellsInBounds(Bounds3 bounds)
        {
            for (int x = bounds.Min.X; x <= bounds.Max.X; x++)
            {
                for (int y = bounds.Min.Y; y <= bounds.Max.Y; y++)
                {
                    for (int z = bounds.Min.Z; z <= bounds.Max.Z; z++)
                    {
                        yield return new IntVector3(x, y, z);
                    }
                }
            }
        }
    }
}
