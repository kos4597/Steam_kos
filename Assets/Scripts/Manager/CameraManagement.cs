using UnityEngine;

namespace Management
{
    public class CameraManagement : BaseManagement
    {
        private Camera m_camera;
        private Transform m_cameraTransform;
        private Vector3 m_originalLocalPosition;
        private float m_originalOrthoSize;

        private float m_shakeTimer;
        private float m_shakeMagnitude;

        private bool m_isZooming;
        private float m_zoomTimer;
        private float m_zoomDuration;
        private float m_zoomedOrthoSize;
        private Transform m_zoomTarget;

        public override void Init()
        {
            m_camera = Camera.main;
            if (m_camera != null)
            {
                m_cameraTransform = m_camera.transform;
                m_originalLocalPosition = m_cameraTransform.localPosition;
                m_originalOrthoSize = m_camera.orthographicSize;
            }
        }

        public override void Update(float deltaTime)
        {
            if (m_cameraTransform == null)
                return;

            UpdateZoom();
            UpdateShake();
        }

        private void UpdateZoom()
        {
            if (!m_isZooming)
                return;

            m_zoomTimer -= Time.unscaledDeltaTime;
            float progress = 1f - Mathf.Clamp01(m_zoomTimer / m_zoomDuration);
            float pulse = 1f - Mathf.Abs(progress * 2f - 1f);

            m_camera.orthographicSize = Mathf.Lerp(m_originalOrthoSize, m_zoomedOrthoSize, pulse);

            if (m_zoomTarget != null)
            {
                Vector3 targetPos = new Vector3(m_zoomTarget.position.x, m_zoomTarget.position.y, m_originalLocalPosition.z);
                m_cameraTransform.localPosition = Vector3.Lerp(m_originalLocalPosition, targetPos, pulse);
            }

            if (m_zoomTimer <= 0f)
            {
                EndZoom();
            }
        }

        private void UpdateShake()
        {
            if (m_isZooming)
                return;

            if (m_shakeTimer > 0f)
            {
                m_shakeTimer -= Time.unscaledDeltaTime;
                Vector2 offset = Random.insideUnitCircle * m_shakeMagnitude;
                m_cameraTransform.localPosition = m_originalLocalPosition + (Vector3)offset;
            }
            else
            {
                m_cameraTransform.localPosition = m_originalLocalPosition;
            }
        }

        private void EndZoom()
        {
            m_isZooming = false;
            m_zoomTarget = null;
            m_camera.orthographicSize = m_originalOrthoSize;
            m_cameraTransform.localPosition = m_originalLocalPosition;
            Time.timeScale = 1f;
        }

        public override void Clear()
        {
            if (m_isZooming)
            {
                EndZoom();
            }

            if (m_cameraTransform != null)
            {
                m_cameraTransform.localPosition = m_originalLocalPosition;
            }
        }

        public override void Reset()
        {
            m_shakeTimer = 0f;

            if (m_isZooming)
            {
                EndZoom();
            }
        }

        public void Shake(float duration, float magnitude)
        {
            if (m_cameraTransform == null || m_isZooming)
                return;

            m_shakeTimer = duration;
            m_shakeMagnitude = magnitude;
        }

        public void ZoomPulse(Transform target, float zoomAmount, float timeScale, float duration)
        {
            if (m_camera == null || target == null)
                return;

            m_isZooming = true;
            m_zoomTimer = duration;
            m_zoomDuration = duration;
            m_zoomedOrthoSize = Mathf.Max(1f, m_originalOrthoSize - zoomAmount);
            m_zoomTarget = target;

            Time.timeScale = timeScale;
        }
    }
}
