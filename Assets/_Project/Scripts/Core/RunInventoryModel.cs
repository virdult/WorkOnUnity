using System;
using System.Collections.Generic;

namespace Project.Core
{
    public sealed class RunInventoryModel
    {
        private static readonly ResourceType[] AllTypes = (ResourceType[])Enum.GetValues(typeof(ResourceType));
        private readonly Dictionary<ResourceType, int> _counts = new();

        public int TotalCollected { get; private set; }

        public event Action<ResourceType, int> OnResourceChanged;
        public event Action<int> OnTotalChanged;

        public RunInventoryModel()
        {
            for (int i = 0; i < AllTypes.Length; i++)
            {
                _counts[AllTypes[i]] = 0;
            }
        }

        public int GetAmount(ResourceType type) => _counts.TryGetValue(type, out int value) ? value : 0;

        public void Add(ResourceType type, int amount)
        {
            if (amount <= 0) return;

            int updated = GetAmount(type) + amount;
            _counts[type] = updated;
            TotalCollected += amount;

            OnResourceChanged?.Invoke(type, updated);
            OnTotalChanged?.Invoke(TotalCollected);
        }

        public void Reset()
        {
            TotalCollected = 0;

            for (int i = 0; i < AllTypes.Length; i++)
            {
                ResourceType type = AllTypes[i];
                _counts[type] = 0;
                OnResourceChanged?.Invoke(type, 0);
            }

            OnTotalChanged?.Invoke(0);
        }
    }
}