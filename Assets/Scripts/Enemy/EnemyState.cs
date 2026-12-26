
public abstract class EnemyState
{
    // Вызывается при входе в состояние  
    public virtual void Enter(Enemy enemy) { }

    // Вызывается каждый кадр  
    public virtual void Update(Enemy enemy) { }

    // Вызывается при выходе из состояния  
    public virtual void Exit(Enemy enemy) { }
}
