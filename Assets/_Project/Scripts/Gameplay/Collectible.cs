using Project.Core;
using UnityEngine;

namespace Project.Gameplay
{
    [RequireComponent(typeof(FallingItem))]
    public sealed class Collectible : MonoBehaviour
    {
        private ResourceType _type;
        private int _amount;

        public ResourceType Type => _type;
        public int Amount => _amount;

        public void Configure(ResourceType type, int amount)
        {
            _type = type;
            _amount = amount;
        }
    }
}