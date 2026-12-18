using System;
using System.Collections.Generic;

namespace Project.Core
{
    [Serializable]
    public struct BankEntry
    {
        public string id;
        public int amount;
    }

    [Serializable]
    public sealed class BankSaveData
    {
        public int version = 1;
        public BankEntry[] entries = Array.Empty<BankEntry>();
    }

    public sealed class ResourceBankModel
    {
        private static readonly ResourceType[] AllTypes = (ResourceType[])Enum.GetValues(typeof(ResourceType));
        private readonly Dictionary<ResourceType, int> _counts = new();

        public event Action<ResourceType, int> OnResourceChanged;

        public ResourceBankModel()
        {
            ResetToZero();
        }

        public int GetAmount(ResourceType type) => _counts.TryGetValue(type, out int value) ? value : 0;

        public void Add(ResourceType type, int amount)
        {
            if (amount <= 0) return;

            int updated = GetAmount(type) + amount;
            _counts[type] = updated;
            OnResourceChanged?.Invoke(type, updated);
        }

        public void SetAmount(ResourceType type, int amount)
        {
            int clamped = Math.Max(0, amount);
            _counts[type] = clamped;
            OnResourceChanged?.Invoke(type, clamped);
        }

        public bool DepositFrom(RunInventoryModel inventory)
        {
            bool depositedAny = false;

            for (int i = 0; i < AllTypes.Length; i++)
            {
                ResourceType type = AllTypes[i];
                int amount = inventory.GetAmount(type);
                if (amount <= 0) continue;

                Add(type, amount);
                depositedAny = true;
            }

            return depositedAny;
        }

        public BankSaveData ToSaveData()
        {
            var entries = new BankEntry[AllTypes.Length];
            for (int i = 0; i < AllTypes.Length; i++)
            {
                ResourceType type = AllTypes[i];
                entries[i] = new BankEntry
                {
                    id = type.ToString(),
                    amount = GetAmount(type)
                };
            }

            return new BankSaveData
            {
                version = 1,
                entries = entries
            };
        }

        public void LoadFromSaveData(BankSaveData data)
        {
            ResetToZero();
            if (data?.entries == null) return;

            for (int i = 0; i < data.entries.Length; i++)
            {
                BankEntry entry = data.entries[i];
                if (!Enum.TryParse(entry.id, true, out ResourceType type)) continue;
                SetAmount(type, entry.amount);
            }
        }

        private void ResetToZero()
        {
            for (int i = 0; i < AllTypes.Length; i++)
            {
                _counts[AllTypes[i]] = 0;
            }
        }
    }
}