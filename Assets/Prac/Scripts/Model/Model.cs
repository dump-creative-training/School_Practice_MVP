using System;

namespace Prac
{
    public class Model
    {
        public const int RequiredUpgradeCoin = 5;
        private const int UpgradeValue = 1;
        private const int BaseGetCoinNum = 1;

        public event Action<int> OnUpgrade;
        public event Action<int> OnCurrentCoinChanged;

        public int CurrentCoinNum { get; private set; }
        public int GetCoinNum { get; private set; }

        public Model()
        {
            GetCoinNum = BaseGetCoinNum;
        }

        public void Upgrade()
        {
            if (!CanUpgrade()) return;
            CurrentCoinNum -= RequiredUpgradeCoin;
            GetCoinNum += UpgradeValue;

            OnUpgrade?.Invoke(GetCoinNum);
            OnCurrentCoinChanged?.Invoke(CurrentCoinNum);
        }

        public void GetCoin()
        {
            CurrentCoinNum += GetCoinNum;
            OnCurrentCoinChanged?.Invoke(CurrentCoinNum);
        }

        public bool CanUpgrade() => CurrentCoinNum >= RequiredUpgradeCoin;
    }
}