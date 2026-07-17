using Core.Animation;

namespace Enemy
{
    public interface IEnemyStateContext
    {
        float DistanceToPlayer { get; }
        IAnimationDriver AnimationDriver { get; }
        MonsterData Data { get; }
        bool CanAttack { get; }

        void ChaseTarget(float speed);
        void SpawnAttackProjectile();
        void StartAttackCooldown();
        void SetAlpha(float alpha);
        void DestroySelf();
    }
}
