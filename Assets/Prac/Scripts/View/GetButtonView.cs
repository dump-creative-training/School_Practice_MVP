using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prac
{
    public class GetButtonView : MonoBehaviour
    {
        public event Action OnClickButton;
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI getNumText;

        public void Initialize(int getNum)
        {
            button.onClick.AddListener(() => OnClickButton?.Invoke());
            SetGetNum(getNum);
        }

        public void SetGetNum(int getNum)
        {
            getNumText.SetText(getNum.ToString());
        }
    }
}