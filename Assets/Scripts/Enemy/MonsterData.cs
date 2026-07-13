using UnityEngine;

namespace Enemy
{
    [CreateAssetMenu(fileName = "MonsterData", menuName = "Steam_kos/Enemy/Monster Data")]
    public class MonsterData : ScriptableObject
    {
        [SerializeField] private float m_detectionRange = 5f;

        public float DetectionRange => m_detectionRange;
    }
}
