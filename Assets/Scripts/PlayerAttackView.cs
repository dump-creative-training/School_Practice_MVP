using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackView : MonoBehaviour
{
    public event Action OnClick;
    [SerializeField] private Button attackButton;

    public void Initialize()
    {
        attackButton.onClick.AddListener(() => OnClick?.Invoke());
    }
}


