using System;

namespace CrystalSiege.Managers
{
    /// <summary>
    /// Manages game resources (gold/money).
    /// </summary>
    public class ResourceManager
    {
        public int Gold { get; private set; }
        public int MaxGold { get; set; }

        public event Action<int>? OnGoldChanged;

        public ResourceManager(int initialGold = 500)
        {
            Gold = initialGold;
            MaxGold = 10000;
        }

        public void AddGold(int amount)
        {
            Gold = Math.Min(Gold + amount, MaxGold);
            OnGoldChanged?.Invoke(Gold);
        }

        public void RemoveGold(int amount)
        {
            if (Gold >= amount)
            {
                Gold -= amount;
                OnGoldChanged?.Invoke(Gold);
                return;
            }
            throw new InvalidOperationException("Insufficient gold!");
        }

        public bool CanAfford(int cost)
        {
            return Gold >= cost;
        }

        public void Reset()
        {
            Gold = 500;
            OnGoldChanged?.Invoke(Gold);
        }
    }
}
