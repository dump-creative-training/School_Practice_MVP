using System;

namespace Prac
{
    public class Model
    {
        private const int BaseRequiredUpgradeCoin = 5;
        private const int UpgradeValue = 1;
        private const int BaseGetCoinNum = 1;

        public event Action<int, int> OnUpgrade;
        public event Action<int> OnCurrentCoinChanged;
        public event Action<int> OnNotifyAddNum;

        public int CurrentCoinNum { get; private set; }
        public int GetCoinNum { get; private set; }

        public int RequiredUpgradeCoin { get; set; }

        public Model()
        {
            GetCoinNum = BaseGetCoinNum;
            RequiredUpgradeCoin = BaseRequiredUpgradeCoin;
        }

        public void Upgrade()
        {
            if (!CanUpgrade()) return;
            CurrentCoinNum -= RequiredUpgradeCoin;
            GetCoinNum += UpgradeValue;

            RequiredUpgradeCoin *= 2;

            OnUpgrade?.Invoke(GetCoinNum, RequiredUpgradeCoin);
            OnCurrentCoinChanged?.Invoke(CurrentCoinNum);
        }

        public void GetCoin()
        {
            CurrentCoinNum += GetCoinNum;
            OnCurrentCoinChanged?.Invoke(CurrentCoinNum);
            OnNotifyAddNum?.Invoke(GetCoinNum);
        }

        public bool CanUpgrade() => CurrentCoinNum >= RequiredUpgradeCoin;
    }
}