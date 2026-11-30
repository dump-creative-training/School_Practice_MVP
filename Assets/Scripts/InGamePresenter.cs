using UnityEngine;

public class InGamePresenter : MonoBehaviour
{
    [SerializeField] private EnemyView enemyView;
    [SerializeField] private PlayerAttackView playerAttackView;

    private InGameModel inGameModel;

    private void Start()
    {
        inGameModel = new InGameModel();

        enemyView.UpdateHP(inGameModel.EnemyHp);
        playerAttackView.Initialize();

        inGameModel.OnUpdateEnemyHp += enemyView.UpdateHP;
        inGameModel.OnClear += () => Debug.Log("Clear");
    }
}




