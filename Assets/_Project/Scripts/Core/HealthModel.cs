using System;

namespace Project.Core
{
    public sealed class HealthModel
    {
        private readonly int _initialHealth;

        public int CurrentHealth { get; private set; }
        public event Action<int> OnHealthChanged;
        public event Action OnDied;

        public HealthModel(int initialHealth)
        {
            _initialHealth = Math.Max(0, initialHealth);
            CurrentHealth = _initialHealth;
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || CurrentHealth <= 0) return;

            CurrentHealth = Math.Max(0, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth);

            if (CurrentHealth == 0)
            {
                OnDied?.Invoke();
            }
        }

        public void Reset()
        {
            CurrentHealth = _initialHealth;
            OnHealthChanged?.Invoke(CurrentHealth);
        }
    }
}