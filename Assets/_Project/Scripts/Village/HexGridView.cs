using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.Village
{
    public sealed class HexGridView : MonoBehaviour
    {
        [Serializable]
        public struct TileSpriteOverride
        {
            public HexTileType type;
            public Sprite sprite;
            public float scaleMultiplier;
        }

        [SerializeField] private TileSpriteOverride[] spriteOverrides = Array.Empty<TileSpriteOverride>();

        private readonly Dictionary<HexCoord, SpriteRenderer> _tileRenderers = new();
        private readonly Dictionary<HexTileType, Color> _tileColors = new();
        private readonly Dictionary<HexTileType, TileSpriteOverride> _overrideLookup = new();

        private Texture2D _hexTexture;
        private Sprite _defaultHexSprite;
        private SpriteRenderer _selectionHighlight;
        private HexGrid _grid;
        private float _hexRadius = 0.65f;

        public void Render(HexGrid grid, VillageConfig config)
        {
            ClearRenderers();

            _grid = grid;
            _hexRadius = Mathf.Max(0.1f, config.hexRadius);

            CacheColors(config);
            CacheOverrides();
            EnsureDefaultHexSprite();

            foreach (HexTileData tile in _grid.AllTiles)
            {
                var go = new GameObject($"Hex_{tile.Coord.Q}_{tile.Coord.R}_{tile.Type}");
                go.transform.SetParent(transform, false);
                Vector2 worldPos = tile.Coord.ToWorldPosition(_hexRadius);
                go.transform.localPosition = new Vector3(worldPos.x, worldPos.y, 0f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = 0;
                ApplyTileVisual(sr, tile.Type);

                _tileRenderers[tile.Coord] = sr;
            }

            CreateSelectionHighlight(ParseColor(config.selectionColorHex, new Color(1f, 0.88f, 0.4f, 0.45f)));
        }

        public void RefreshTile(HexCoord coord)
        {
            if (_grid == null || !_grid.TryGetTile(coord, out HexTileData tile)) return;
            if (_tileRenderers.TryGetValue(coord, out SpriteRenderer sr))
            {
                ApplyTileVisual(sr, tile.Type);
            }
        }

        public void SetSelection(HexCoord coord, bool visible)
        {
            if (_selectionHighlight == null) return;

            if (!visible || _grid == null || !_grid.Contains(coord))
            {
                _selectionHighlight.gameObject.SetActive(false);
                return;
            }

            Vector2 worldPos = coord.ToWorldPosition(_hexRadius);
            _selectionHighlight.transform.localPosition = new Vector3(worldPos.x, worldPos.y, 0f);
            _selectionHighlight.gameObject.SetActive(true);
        }

        public bool TryPickTile(Vector2 worldPosition, out HexTileData tile)
        {
            tile = null;
            if (_grid == null) return false;

            Vector3 localPos = transform.InverseTransformPoint(
                new Vector3(worldPosition.x, worldPosition.y, transform.position.z)
            );
            HexCoord coord = HexCoord.FromWorldPosition(new Vector2(localPos.x, localPos.y), _hexRadius);
            return _grid.TryGetTile(coord, out tile);
        }

        private void ApplyTileVisual(SpriteRenderer sr, HexTileType type)
        {
            if (_overrideLookup.TryGetValue(type, out TileSpriteOverride custom) && custom.sprite != null)
            {
                float mult = custom.scaleMultiplier > 0f ? custom.scaleMultiplier : 1f;
                sr.sprite = custom.sprite;
                sr.color = Color.white;
                sr.transform.localScale = Vector3.one * (_hexRadius * mult);
                return;
            }

            sr.sprite = _defaultHexSprite;
            sr.color = _tileColors.TryGetValue(type, out Color color) ? color : Color.magenta;
            sr.transform.localScale = Vector3.one * _hexRadius;
        }

        private void CacheColors(VillageConfig config)
        {
            _tileColors.Clear();
            _tileColors[HexTileType.Grass] = ParseColor(config.grassColorHex, new Color(0.46f, 0.66f, 0.35f));
            _tileColors[HexTileType.BuildSlot] = ParseColor(config.buildSlotColorHex, new Color(0.76f, 0.61f, 0.42f));
            _tileColors[HexTileType.TownCenter] = ParseColor(config.townCenterColorHex, new Color(0.65f, 0.43f, 0.22f));
            _tileColors[HexTileType.Forest] = ParseColor(config.forestColorHex, new Color(0.18f, 0.49f, 0.20f));
            _tileColors[HexTileType.Stone] = ParseColor(config.stoneColorHex, new Color(0.38f, 0.40f, 0.42f));
            _tileColors[HexTileType.Iron] = ParseColor(config.ironColorHex, Color.white);
            _tileColors[HexTileType.BerryBush] = ParseColor(config.berryBushColorHex, new Color(0.91f, 0.26f, 0.58f));
        }

        private void CacheOverrides()
        {
            _overrideLookup.Clear();
            if (spriteOverrides == null) return;

            for (int i = 0; i < spriteOverrides.Length; i++)
            {
                _overrideLookup[spriteOverrides[i].type] = spriteOverrides[i];
            }
        }

        private void EnsureDefaultHexSprite()
        {
            if (_defaultHexSprite != null) return;

            const int size = 64;
            const float ppu = 32f;
            const float halfSqrt3 = HexCoord.Sqrt3 * 0.5f;
            const float invSqrt3 = 1f / HexCoord.Sqrt3;

            _hexTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] pixels = new Color[size * size];
            for (int py = 0; py < size; py++)
            {
                float ny = (py + 0.5f) / size * 2f - 1f;
                float ay = Mathf.Abs(ny);

                for (int px = 0; px < size; px++)
                {
                    float nx = (px + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);

                    float hexDist = Mathf.Max(ax / halfSqrt3, ax * invSqrt3 + ay);
                    Color c;
                    if (hexDist <= 0.88f)
                    {
                        c = Color.white;
                    }
                    else if (hexDist <= 0.98f)
                    {
                        c = new Color(0.72f, 0.72f, 0.72f, 1f);
                    }
                    else
                    {
                        c = Color.clear;
                    }

                    pixels[py * size + px] = c;
                }
            }

            _hexTexture.SetPixels(pixels);
            _hexTexture.Apply();

            _defaultHexSprite = Sprite.Create(
                _hexTexture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                ppu,
                0,
                SpriteMeshType.FullRect
            );
        }

        private void CreateSelectionHighlight(Color color)
        {
            var go = new GameObject("SelectionHighlight");
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * (_hexRadius * 1.03f);
            go.SetActive(false);

            _selectionHighlight = go.AddComponent<SpriteRenderer>();
            _selectionHighlight.sprite = _defaultHexSprite;
            _selectionHighlight.color = new Color(color.r, color.g, color.b, 0.35f);
            _selectionHighlight.sortingOrder = 5;
        }

        private static Color ParseColor(string hex, Color fallback)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color parsed) ? parsed : fallback;
        }

        private void ClearRenderers()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            _tileRenderers.Clear();
            _selectionHighlight = null;
        }

        private void OnDestroy()
        {
            if (_defaultHexSprite != null) Destroy(_defaultHexSprite);
            if (_hexTexture != null) Destroy(_hexTexture);
        }
    }
}