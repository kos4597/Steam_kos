using UnityEngine;

namespace Player
{
    /// <summary>
    /// Animator가 ActorPlayer와 다른(자식) GameObject에 있을 때,
    /// Animation Event를 받아서 부모의 ActorPlayer로 중계하는 컴포넌트.
    /// Animator가 붙은 GameObject에 이 컴포넌트를 같이 붙이면 된다.
    /// </summary>
    public class PlayerAnimationEventRelay : MonoBehaviour
    {
        private ActorPlayer m_actorPlayer;

        private void Awake()
        {
            m_actorPlayer = GetComponentInParent<ActorPlayer>();
        }

        public void OnAttackHit()
        {
            m_actorPlayer.OnAttackHit();
        }

        public void OnAttackFinished()
        {
            m_actorPlayer.OnAttackFinished();
        }
    }
}
