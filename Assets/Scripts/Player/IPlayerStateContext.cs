using Core.Animation;
using UnityEngine;

namespace Player
{
    public interface IPlayerStateContext
    {
        Vector2 MoveInput { get; }
        IAnimationDriver AnimationDriver { get; }

        void Move(Vector2 direction);
    }
}
