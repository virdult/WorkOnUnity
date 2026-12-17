using UnityEngine;

namespace Project.Gameplay
{
    [RequireComponent(typeof(FallingItem))]
    public sealed class Collectible : MonoBehaviour
    {
        [SerializeField] private int pointValue = 10;

        public int PointValue => pointValue;
    }
}