using Core.Animation;
using UnityEngine;

namespace Actor
{
    public abstract class ActorBase : MonoBehaviour
    {
        [SerializeField] private Animator m_animator;
        [SerializeField] private int m_maxHealth = 100;

        public int MaxHealth => m_maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public IAnimationDriver AnimationDriver { get; private set; }

        protected virtual void Awake()
        {
            AnimationDriver = new AnimatorAnimationDriver(m_animator);
            CurrentHealth = m_maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

            if (IsDead)
            {
                Die();
            }
        }

        protected virtual void Die() { }
    }
}
