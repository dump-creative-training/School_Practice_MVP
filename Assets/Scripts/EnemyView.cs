using UnityEngine;
using TMPro;

public class EnemyView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hpText;

    public void UpdateHP(int hp)
    {
        hpText.SetText($"HP : {hp}");
    }
}



