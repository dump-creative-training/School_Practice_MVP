using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace Prac
{
    public class UpgradeButtonView : MonoBehaviour
    {
        public event Action OnClickButton;

        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI requireNumText;

        public void Initialize(int requireNum)
        {
            button.onClick.AddListener(() => OnClickButton?.Invoke());
            requireNumText.SetText(requireNum.ToString());
            button.interactable = false;
        }

        public void SetInteractable(bool interactable)
        {
            button.interactable = interactable;
        }
    }
}