using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    private const int MaxHp = 100;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private Button attackButton;

    private int currentHp;

    void Start()
    {
        currentHp = MaxHp;
        attackButton.onClick.AddListener(() => TakeDamage(10));
        UpdateUI();
    }

    private void TakeDamage(int damage)
    {
        currentHp = Mathf.Max(currentHp - damage, 0);
        UpdateUI();
        if (currentHp == 0) Debug.Log("Clear");
    }

    private void UpdateUI()
    {
        hpText.SetText($"HP : {currentHp}");
    }
}



