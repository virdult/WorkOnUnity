using Project.Core;

namespace Project.Village
{
    public enum HexTileType
    {
        Grass,
        BuildSlot,
        TownCenter,
        Forest,
        Stone,
        Iron,
        BerryBush
    }

    public static class HexTileTypeExtensions
    {
        public static bool IsDefaultWalkable(this HexTileType type)
        {
            return type == HexTileType.Grass
                || type == HexTileType.BuildSlot
                || type == HexTileType.TownCenter;
        }

        public static bool TryGetResourceType(this HexTileType type, out ResourceType resourceType)
        {
            switch (type)
            {
                case HexTileType.Forest:
                    resourceType = ResourceType.Wood;
                    return true;
                case HexTileType.Stone:
                    resourceType = ResourceType.Stone;
                    return true;
                case HexTileType.Iron:
                    resourceType = ResourceType.Iron;
                    return true;
                case HexTileType.BerryBush:
                    resourceType = ResourceType.Food;
                    return true;
                default:
                    resourceType = default;
                    return false;
            }
        }

        public static string ToDisplayName(this HexTileType type)
        {
            switch (type)
            {
                case HexTileType.BuildSlot: return "Build Slot";
                case HexTileType.TownCenter: return "Town Storage";
                case HexTileType.BerryBush: return "Berry Bushes";
                default: return type.ToString();
            }
        }
    }
}