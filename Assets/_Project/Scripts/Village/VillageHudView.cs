using System;
using Project.Core;
using Project.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Village
{
    public sealed class VillageHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text woodText;
        [SerializeField] private TMP_Text stoneText;
        [SerializeField] private TMP_Text foodText;
        [SerializeField] private TMP_Text ironText;
        [SerializeField] private Image woodIcon;
        [SerializeField] private Image stoneIcon;
        [SerializeField] private Image foodIcon;
        [SerializeField] private Image ironIcon;
        [SerializeField] private TMP_Text dayTimeText;
        [SerializeField] private TMP_Text selectedTileText;
        [SerializeField] private Button supplyRunButton;

        public event Action OnSupplyRunClicked;

        private void OnEnable()
        {
            if (supplyRunButton != null)
            {
                supplyRunButton.onClick.AddListener(HandleSupplyRunClicked);
            }
        }

        private void OnDisable()
        {
            if (supplyRunButton != null)
            {
                supplyRunButton.onClick.RemoveListener(HandleSupplyRunClicked);
            }
        }

        public void ApplyIcons(ResourceVisualSet visualSet)
        {
            if (visualSet == null) return;

            ApplyIcon(woodIcon, visualSet.GetIconSprite(ResourceType.Wood));
            ApplyIcon(stoneIcon, visualSet.GetIconSprite(ResourceType.Stone));
            ApplyIcon(foodIcon, visualSet.GetIconSprite(ResourceType.Food));
            ApplyIcon(ironIcon, visualSet.GetIconSprite(ResourceType.Iron));
        }

        public void SetBank(int wood, int stone, int food, int iron)
        {
            if (woodText != null) woodText.SetText("{0}", wood);
            if (stoneText != null) stoneText.SetText("{0}", stone);
            if (foodText != null) foodText.SetText("{0}", food);
            if (ironText != null) ironText.SetText("{0}", iron);
        }

        public void SetDayTimeText(string text)
        {
            if (dayTimeText != null) dayTimeText.text = text;
        }

        public void SetSelectedTileText(string text)
        {
            if (selectedTileText != null) selectedTileText.text = text;
        }

        private static void ApplyIcon(Image image, Sprite sprite)
        {
            if (image == null || sprite == null) return;
            image.sprite = sprite;
            image.preserveAspect = true;
        }

        private void HandleSupplyRunClicked() => OnSupplyRunClicked?.Invoke();
    }
}