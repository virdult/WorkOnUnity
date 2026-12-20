using System;
using System.Collections.Generic;

namespace Project.Village
{
    public static class HexGridGenerator
    {
        private static readonly HexCoord[] FixedBuildSlots =
        {
            new HexCoord(2, 0),
            new HexCoord(0, 2),
            new HexCoord(-2, 2),
            new HexCoord(-2, 0),
            new HexCoord(0, -2),
            new HexCoord(2, -2)
        };

        public static HexGrid Generate(int mapRadius, int seed)
        {
            int radius = Math.Max(4, mapRadius);
            var grid = new HexGrid(radius);

            for (int q = -radius; q <= radius; q++)
            {
                int rMin = Math.Max(-radius, -q - radius);
                int rMax = Math.Min(radius, -q + radius);
                for (int r = rMin; r <= rMax; r++)
                {
                    grid.SetTile(new HexCoord(q, r), HexTileType.Grass);
                }
            }

            grid.SetTile(HexCoord.Zero, HexTileType.TownCenter);

            for (int i = 0; i < FixedBuildSlots.Length; i++)
            {
                grid.SetTile(FixedBuildSlots[i], HexTileType.BuildSlot, i);
            }

            var rng = new Random(seed);

            // Guaranteed starter deposits accessible right outside the build ring.
            GrowCluster(grid, new HexCoord(3, 0), HexTileType.Forest, 3, 3, rng);
            GrowCluster(grid, new HexCoord(-3, 0), HexTileType.Stone, 3, 3, rng);
            GrowCluster(grid, new HexCoord(0, 3), HexTileType.BerryBush, 3, 3, rng);
            GrowCluster(grid, new HexCoord(0, -4), HexTileType.Iron, 2, 4, rng);

            int outerClusterCount = Math.Max(8, radius * 2);
            var candidates = new List<HexCoord>();
            foreach (HexTileData tile in grid.AllTiles)
            {
                if (tile.Type == HexTileType.Grass && tile.Coord.DistanceTo(HexCoord.Zero) >= 4)
                {
                    candidates.Add(tile.Coord);
                }
            }

            for (int i = 0; i < outerClusterCount && candidates.Count > 0; i++)
            {
                HexCoord origin = candidates[rng.Next(candidates.Count)];
                int dist = origin.DistanceTo(HexCoord.Zero);
                HexTileType type = PickResourceType(rng, dist);
                int minDist = type == HexTileType.Iron ? 5 : 4;
                if (dist < minDist) continue;

                int size = type == HexTileType.Iron ? rng.Next(2, 4) : rng.Next(3, 6);
                GrowCluster(grid, origin, type, size, minDist, rng);
            }

            return grid;
        }

        private static HexTileType PickResourceType(Random rng, int distanceFromCenter)
        {
            double roll = rng.NextDouble();
            if (distanceFromCenter >= 5 && roll < 0.14) return HexTileType.Iron;
            if (roll < 0.46) return HexTileType.Forest;
            if (roll < 0.74) return HexTileType.Stone;
            return HexTileType.BerryBush;
        }

        private static void GrowCluster(
            HexGrid grid,
            HexCoord origin,
            HexTileType type,
            int targetCount,
            int minDistFromCenter,
            Random rng)
        {
            if (!TryPlace(grid, origin, type, minDistFromCenter)) return;

            int placed = 1;
            HexCoord current = origin;
            var openNeighbors = new List<HexCoord>(6);

            for (int step = 0; step < targetCount * 3 && placed < targetCount; step++)
            {
                openNeighbors.Clear();
                for (int d = 0; d < HexCoord.Directions.Length; d++)
                {
                    HexCoord next = current + HexCoord.Directions[d];
                    if (next.DistanceTo(HexCoord.Zero) < minDistFromCenter) continue;
                    if (grid.TryGetTile(next, out HexTileData tile) && tile.Type == HexTileType.Grass)
                    {
                        openNeighbors.Add(next);
                    }
                }

                if (openNeighbors.Count == 0) break;

                current = openNeighbors[rng.Next(openNeighbors.Count)];
                if (TryPlace(grid, current, type, minDistFromCenter))
                {
                    placed++;
                }
            }
        }

        private static bool TryPlace(HexGrid grid, HexCoord coord, HexTileType type, int minDistFromCenter)
        {
            if (coord.DistanceTo(HexCoord.Zero) < minDistFromCenter) return false;
            if (!grid.TryGetTile(coord, out HexTileData tile) || tile.Type != HexTileType.Grass) return false;

            grid.SetTile(coord, type);
            return true;
        }
    }
}