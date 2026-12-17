using UnityEngine;

namespace Project.Gameplay
{
    [RequireComponent(typeof(FallingItem))]
    public sealed class Obstacle : MonoBehaviour
    {
        [SerializeField] private int damage = 1;

        public int Damage => damage;
    }
}