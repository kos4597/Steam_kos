using Core.Animation;
using UnityEngine;

namespace Actor
{
    public abstract class ActorBase : MonoBehaviour
    {
        [SerializeField] private Animator m_animator;
        [SerializeField] private SpriteRenderer m_spriteRenderer;
        public Vector2 Direction => m_Direction;

        protected Vector2 m_Direction;
        [SerializeField] private int m_maxHealth = 100;

        public int MaxHealth => m_maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public IAnimationDriver AnimationDriver { get; private set; }

        protected virtual void Awake()
        {
            AnimationDriver = new AnimatorAnimationDriver(m_animator);
            CurrentHealth = m_maxHealth;
            m_Direction = Vector2.right;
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

        public virtual void SetActorDirection(Vector3 direction)
        {
            if (direction.x > 0f)
            {
                m_Direction = Vector3.right;
            }
            else if (direction.x < 0f)
            {
                m_Direction = Vector3.left;
            }
        }

        protected virtual void LateUpdate()
        {
            if (m_spriteRenderer != null)
            {
                m_spriteRenderer.flipX = m_Direction.x < 0f;
            }
        }

        protected virtual void Die() { }
    }
}
