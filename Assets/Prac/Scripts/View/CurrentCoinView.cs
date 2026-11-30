using TMPro;
using UnityEngine;

namespace Prac
{
    public class CurrentCoinView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI currentNumText;

        public void SetNum(int num)
        {
            currentNumText.SetText(num.ToString("N0"));
        }
    }
}