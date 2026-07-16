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
            if (m_animator == null)
                return;

            m_animator.Play(stateName);
        }
    }
}
