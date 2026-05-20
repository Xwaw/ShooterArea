namespace Game.Entities.Enemy.Behaviours
{
    public interface IEnemyBehaviour
    {
        void Enter();
        void Tick();
        void Exit();
    }
}
