using System.Collections.Generic;
using UnityEngine;

namespace Project.Village
{
    public sealed class HexTileData
    {
        public HexCoord Coord { get; }
        public HexTileType Type { get; set; }
        public bool IsWalkable { get; set; }
        public int BuildSlotIndex { get; set; } = -1;

        public HexTileData(HexCoord coord, HexTileType type, bool isWalkable, int buildSlotIndex = -1)
        {
            Coord = coord;
            Type = type;
            IsWalkable = isWalkable;
            BuildSlotIndex = buildSlotIndex;
        }
    }

    public sealed class HexGrid
    {
        private readonly Dictionary<HexCoord, HexTileData> _tiles = new();

        public int MapRadius { get; }
        public IEnumerable<HexTileData> AllTiles => _tiles.Values;
        public int TileCount => _tiles.Count;

        public HexGrid(int mapRadius)
        {
            MapRadius = Mathf.Max(1, mapRadius);
        }

        public bool Contains(HexCoord coord) => _tiles.ContainsKey(coord);

        public bool TryGetTile(HexCoord coord, out HexTileData tile) => _tiles.TryGetValue(coord, out tile);

        public void SetTile(HexCoord coord, HexTileType type, int buildSlotIndex = -1)
        {
            bool walkable = type.IsDefaultWalkable();
            if (_tiles.TryGetValue(coord, out HexTileData existing))
            {
                existing.Type = type;
                existing.IsWalkable = walkable;
                existing.BuildSlotIndex = buildSlotIndex;
            }
            else
            {
                _tiles[coord] = new HexTileData(coord, type, walkable, buildSlotIndex);
            }
        }

        public void GetWalkableNeighbors(HexCoord coord, List<HexCoord> results)
        {
            results.Clear();
            for (int i = 0; i < HexCoord.Directions.Length; i++)
            {
                HexCoord neighbor = coord + HexCoord.Directions[i];
                if (_tiles.TryGetValue(neighbor, out HexTileData tile) && tile.IsWalkable)
                {
                    results.Add(neighbor);
                }
            }
        }

        public Vector2 GetHalfWorldExtents(float hexRadius)
        {
            float halfX = (MapRadius + 1f) * HexCoord.Sqrt3 * hexRadius;
            float halfY = (MapRadius + 1f) * 1.5f * hexRadius;
            return new Vector2(halfX, halfY);
        }
    }
}