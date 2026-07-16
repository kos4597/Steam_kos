using Core.Animation;
using UnityEngine;

namespace Actor
{
    public class AnimFeature : FeatureBase
    {
        public IAnimationDriver AnimationDriver { get; }

        public AnimFeature(ActorBase owner, Animator animator) : base(owner)
        {
            AnimationDriver = new AnimatorAnimationDriver(animator);
        }

        public void Play(string stateName)
        {
            AnimationDriver.Play(stateName);
        }
    }
}
