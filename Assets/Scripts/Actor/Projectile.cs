using System.Collections.Generic;
using UnityEngine;

namespace Actor
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float m_speed = 10f;
        [SerializeField] private float m_lifetime = 3f;
        [SerializeField] private float m_hitRadius = 0.2f;

        private readonly HashSet<ActorBase> m_hitTargets = new();

        private Vector2 m_direction;
        private int m_damage;
        private LayerMask m_hitLayer;
        private float m_elapsed;

        public void Init(Vector2 direction, int damage, LayerMask hitLayer, float? speed = null, float? hitRadius = null)
        {
            m_direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
            m_damage = damage;
            m_hitLayer = hitLayer;

            if (speed.HasValue)
            {
                m_speed = speed.Value;
            }

            if (hitRadius.HasValue)
            {
                m_hitRadius = hitRadius.Value;
            }

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (m_direction.x < 0f ? -1f : 1f);
            transform.localScale = scale;
        }

        private void Update()
        {
            transform.position += (Vector3)(m_direction * m_speed * Time.deltaTime);

            var hits = Physics2D.OverlapCircleAll(transform.position, m_hitRadius, m_hitLayer);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<ActorBase>(out var actor) && m_hitTargets.Add(actor))
                {
                    actor.TakeDamage(m_damage);
                }
            }

            m_elapsed += Time.deltaTime;
            if (m_elapsed >= m_lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
