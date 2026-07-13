using UnityEngine;

namespace Core.Animation
{
    public class AnimatorAnimationDriver : IAnimationDriver
    {
        private readonly Animator m_animator;

        public AnimatorAnimationDriver(Animator animator)
        {
            m_animator = animator;
        }

        public void Play(string stateName)
        {
            m_animator.Play(stateName);
        }
    }
}
