using System;
using System.Collections.Generic;
using System.Text;
using DOESUE.Math;

namespace DOESUE.Core
{
    public class Bounds3
    {
        public readonly IntVector3 Min;
        public readonly IntVector3 Max;

        public Bounds3(IntVector3 min, IntVector3 max)
        {
            Min = min;
            Max = max;
        }

        public bool Contains(IntVector3 point)
        {
            return point.X >= Min.X && point.X <= Max.X &&
                   point.Y >= Min.Y && point.Y <= Max.Y &&
                   point.Z >= Min.Z && point.Z <= Max.Z;
        }
        public bool Intersects(Bounds3 other)
        {
            return !(other.Max.X < Min.X || other.Min.X > Max.X ||
                     other.Max.Y < Min.Y || other.Min.Y > Max.Y ||
                     other.Max.Z < Min.Z || other.Min.Z > Max.Z);
        }

        public IntVector3 Size()
        {
            return new IntVector3(Max.X - Min.X, Max.Y - Min.Y, Max.Z - Min.Z);
        }

            public override string ToString()
            => $"Min: {Min}, Max: {Max}";
    }
}
