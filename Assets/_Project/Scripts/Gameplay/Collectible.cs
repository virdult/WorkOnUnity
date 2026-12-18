using UnityEngine;

namespace Project.Gameplay
{
    public enum CollectibleType
    {
        Standard,
        Bonus
    }

    [RequireComponent(typeof(FallingItem))]
    public sealed class Collectible : MonoBehaviour
    {
        [SerializeField] private CollectibleType type = CollectibleType.Standard;

        public CollectibleType Type => type;
    }
}