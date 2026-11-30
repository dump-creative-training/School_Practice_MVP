using UnityEngine;

namespace Prac
{
    public class Presenter : MonoBehaviour
    {
        [SerializeField] private CurrentCoinView currentCoinView;
        [SerializeField] private GetButtonView getButtonView;
        [SerializeField] private UpgradeButtonView upgradeButtonView;
        [SerializeField] private AddNumText addNumTextPrefab;
        [SerializeField] private Transform addNumTextParent;

        private Model model;

        void Start()
        {
            model = new Model();
            model.OnCurrentCoinChanged += CurrentCoinChanged;
            model.OnUpgrade += Upgrade;
            model.OnNotifyAddNum += ShowAddNum;

            currentCoinView.SetNum(model.CurrentCoinNum);

            getButtonView.Initialize(model.GetCoinNum);
            getButtonView.OnClickButton += model.GetCoin;

            upgradeButtonView.Initialize(model.RequiredUpgradeCoin);
            upgradeButtonView.OnClickButton += model.Upgrade;
        }

        private void CurrentCoinChanged(int currentCoin)
        {
            currentCoinView.SetNum(currentCoin);
            upgradeButtonView.SetInteractable(model.CanUpgrade());
        }

        private void Upgrade(int getCoinNum, int requireNum)
        {
            getButtonView.SetGetNum(getCoinNum);
            upgradeButtonView.SetRequireNum(requireNum);
            upgradeButtonView.SetInteractable(model.CanUpgrade());
        }

        private void ShowAddNum(int addNum)
        {
            AddNumText addNumText = Instantiate(addNumTextPrefab, addNumTextParent);
            addNumText.Play(addNum);
        }
    }
}