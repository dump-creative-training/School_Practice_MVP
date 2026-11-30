using UnityEngine;

namespace Prac
{
    public class Presenter : MonoBehaviour
    {
        [SerializeField] private CurrentCoinView currentCoinView;
        [SerializeField] private GetButtonView getButtonView;
        [SerializeField] private UpgradeButtonView upgradeButtonView;

        private Model model;

        void Start()
        {
            model = new Model();
        }
    }
}