using System;

public class InGameModel
{
    private const int PlayerAttack = 10;
    private const int MaxEnemyHp = 100;

    public event Action<int> OnUpdateEnemyHp;
    public event Action OnClear;

    public int EnemyHp { get; private set; } = MaxEnemyHp;

    public void Attack()
    {
        if (EnemyHp == 0) return;

        EnemyHp = Math.Max(EnemyHp - PlayerAttack, 0);
        OnUpdateEnemyHp?.Invoke(EnemyHp);
        if (EnemyHp == 0) OnClear?.Invoke();
    }
}


