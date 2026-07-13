using Core.Animation;

namespace Enemy
{
    public interface IEnemyStateContext
    {
        float DistanceToPlayer { get; }
        IAnimationDriver AnimationDriver { get; }
    }
}
