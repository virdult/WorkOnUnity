using System;
using UnityEngine;

namespace Project.Village
{
    public readonly struct HexCoord : IEquatable<HexCoord>
    {
        public const float Sqrt3 = 1.7320508f;
        private const float InvSqrt3 = 0.57735026f;

        public static readonly HexCoord Zero = new HexCoord(0, 0);

        public static readonly HexCoord[] Directions =
        {
            new HexCoord(1, 0),
            new HexCoord(1, -1),
            new HexCoord(0, -1),
            new HexCoord(-1, 0),
            new HexCoord(-1, 1),
            new HexCoord(0, 1)
        };

        public readonly int Q;
        public readonly int R;

        public int S => -Q - R;

        public HexCoord(int q, int r)
        {
            Q = q;
            R = r;
        }

        public int DistanceTo(HexCoord other)
        {
            int dq = Q - other.Q;
            int dr = R - other.R;
            return (Math.Abs(dq) + Math.Abs(dq + dr) + Math.Abs(dr)) / 2;
        }

        public HexCoord GetNeighbor(int directionIndex)
        {
            HexCoord dir = Directions[directionIndex];
            return new HexCoord(Q + dir.Q, R + dir.R);
        }

        public Vector2 ToWorldPosition(float hexRadius)
        {
            float x = hexRadius * Sqrt3 * (Q + R * 0.5f);
            float y = hexRadius * 1.5f * R;
            return new Vector2(x, y);
        }

        public static HexCoord FromWorldPosition(Vector2 worldPos, float hexRadius)
        {
            if (hexRadius <= 0f) return Zero;

            float q = (InvSqrt3 * worldPos.x - worldPos.y / 3f) / hexRadius;
            float r = (2f / 3f * worldPos.y) / hexRadius;
            return Round(q, r);
        }

        private static HexCoord Round(float fq, float fr)
        {
            float fs = -fq - fr;
            int rq = (int)Math.Round(fq);
            int rr = (int)Math.Round(fr);
            int rs = (int)Math.Round(fs);

            float dq = Math.Abs(rq - fq);
            float dr = Math.Abs(rr - fr);
            float ds = Math.Abs(rs - fs);

            if (dq > dr && dq > ds)
            {
                rq = -rr - rs;
            }
            else if (dr > ds)
            {
                rr = -rq - rs;
            }

            return new HexCoord(rq, rr);
        }

        public bool Equals(HexCoord other) => Q == other.Q && R == other.R;

        public override bool Equals(object obj) => obj is HexCoord other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Q, R);

        public static bool operator ==(HexCoord left, HexCoord right) => left.Equals(right);

        public static bool operator !=(HexCoord left, HexCoord right) => !left.Equals(right);

        public static HexCoord operator +(HexCoord a, HexCoord b) => new HexCoord(a.Q + b.Q, a.R + b.R);

        public static HexCoord operator -(HexCoord a, HexCoord b) => new HexCoord(a.Q - b.Q, a.R - b.R);

        public override string ToString() => $"({Q}, {R})";
    }
}