using System;
using System.Collections.Generic;
using System.Data;
using System.Net.NetworkInformation;
using System.Text;

namespace DOESUE.Math
{
    public class IntVector3
    {
        public readonly int X;
        public readonly int Y;
        public readonly int Z;

        public IntVector3(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static IntVector3 Zero => new IntVector3(0, 0, 0);

        public static IntVector3 operator +(IntVector3 a, IntVector3 b)
    => new IntVector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static IntVector3 operator -(IntVector3 a, IntVector3 b)
            => new IntVector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static IntVector3 operator *(IntVector3 a, int scalar)
    => new IntVector3(a.X * scalar, a.Y * scalar, a.Z * scalar);

        public static IntVector3 Up => new IntVector3(0, 1, 0);
        public static IntVector3 Down => new IntVector3(0, -1, 0);

        public static IntVector3 Right => new IntVector3(1, 0, 0);
        public static IntVector3 Left => new IntVector3(-1, 0, 0);

        public static IntVector3 Forward => new IntVector3(0, 0, 1);
        public static IntVector3 Back => new IntVector3(0, 0, -1);
        public override string ToString()
        => $"({X}, {Y}, {Z})";

        public override bool Equals(object? obj)
        {
            if (obj is not IntVector3 other) return false;
            return X == other.X && Y == other.Y && Z == other.Z;
        }
        public static bool operator ==(IntVector3 a, IntVector3 b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }

        public static bool operator !=(IntVector3 a, IntVector3 b)
        {
            return !(a == b);
        }
        public override int GetHashCode()
         => HashCode.Combine(X, Y, Z);
    }
}
