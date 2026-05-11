using System;
using System.Collections.Generic;
using System.Text;

namespace DOESUE.Math
{
    public readonly struct DoubleVector3
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Z;
        public DoubleVector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        public static DoubleVector3 Zero => new DoubleVector3(0, 0, 0);

        public static DoubleVector3 operator +(DoubleVector3 a, DoubleVector3 b)
            => new DoubleVector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static DoubleVector3 operator -(DoubleVector3 a, DoubleVector3 b)
            => new DoubleVector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public override string ToString()
        => $"({X:F3}, {Y:F3}, {Z:F3})";

        public static DoubleVector3 operator *(DoubleVector3 v, double s)
    => new DoubleVector3(v.X * s, v.Y * s, v.Z * s);

        public double Length()
        {
            return (X * X + Y * Y + Z * Z);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not DoubleVector3 other) return false;
            return X == other.X && Y == other.Y && Z == other.Z;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }
    }
}
