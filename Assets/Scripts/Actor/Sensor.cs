using UnityEngine;

namespace Actor
{
    public class Sensor : MonoBehaviour
    {
        [SerializeField] private LayerMask m_targetLayer;

        private int m_collisionCount;
        private float m_disableTimer;

        public bool IsDetected => m_disableTimer <= 0f && m_collisionCount > 0;

        private void OnEnable()
        {
            m_collisionCount = 0;
        }

        private void Update()
        {
            if (m_disableTimer > 0f)
            {
                m_disableTimer -= Time.deltaTime;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsInTargetLayer(other))
            {
                m_collisionCount++;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsInTargetLayer(other))
            {
                m_collisionCount--;
            }
        }

        public void Disable(float duration)
        {
            m_disableTimer = duration;
        }

        private bool IsInTargetLayer(Collider2D other)
        {
            return (m_targetLayer.value & (1 << other.gameObject.layer)) != 0;
        }
    }
}
