using Project.Core;
using Project.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Village
{
    public sealed class VillageBootstrapper : MonoBehaviour
    {
        [SerializeField] private TextAsset configJson;
        [SerializeField] private ResourceVisualSet resourceVisualSet;
        [SerializeField] private HexGridView hexGridView;
        [SerializeField] private VillageCameraController cameraController;
        [SerializeField] private VillageHudView hudView;

        private GameConfig _config;
        private ResourceBankModel _bankModel;
        private BankSaveStore _bankStore;
        private HexGrid _grid;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _config = JsonUtility.FromJson<GameConfig>(configJson.text);

            _bankStore = new BankSaveStore();
            _bankModel = new ResourceBankModel();
            _bankModel.LoadFromSaveData(_bankStore.Load());

            _grid = HexGridGenerator.Generate(_config.village.mapRadius, _config.village.mapSeed);
        }

        private void OnEnable()
        {
            cameraController.OnWorldTapped += HandleWorldTapped;
            hudView.OnSupplyRunClicked += HandleSupplyRunClicked;
        }

        private void Start()
        {
            hexGridView.Render(_grid, _config.village);
            cameraController.Configure(_config.village, _grid.GetHalfWorldExtents(_config.village.hexRadius));

            hudView.ApplyIcons(resourceVisualSet);
            hudView.SetBank(
                _bankModel.GetAmount(ResourceType.Wood),
                _bankModel.GetAmount(ResourceType.Stone),
                _bankModel.GetAmount(ResourceType.Food),
                _bankModel.GetAmount(ResourceType.Iron)
            );
            hudView.SetDayTimeText("Day 1 — 08:00");
            hudView.SetSelectedTileText("Tap a tile");
        }

        private void OnDisable()
        {
            cameraController.OnWorldTapped -= HandleWorldTapped;
            hudView.OnSupplyRunClicked -= HandleSupplyRunClicked;
        }

        private void HandleWorldTapped(Vector2 worldPos)
        {
            if (hexGridView.TryPickTile(worldPos, out HexTileData tile))
            {
                hexGridView.SetSelection(tile.Coord, true);
                string label = tile.BuildSlotIndex >= 0
                    ? $"{tile.Type.ToDisplayName()} #{tile.BuildSlotIndex} {tile.Coord}"
                    : $"{tile.Type.ToDisplayName()} {tile.Coord}";
                hudView.SetSelectedTileText(label);
            }
            else
            {
                hexGridView.SetSelection(HexCoord.Zero, false);
                hudView.SetSelectedTileText(string.Empty);
            }
        }

        private void HandleSupplyRunClicked()
        {
            if (string.IsNullOrEmpty(_config.scenes.minigameSceneName))
            {
                Debug.LogError("scenes.minigameSceneName is empty in GameConfig.json.");
                return;
            }

            SceneManager.LoadScene(_config.scenes.minigameSceneName);
        }
    }
}