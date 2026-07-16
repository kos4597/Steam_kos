using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Management
{
    /// <summary>
    /// PlayerInput(Send Messages)을 붙이는 씬 오브젝트용 컴포넌트.
    /// InputManagement가 이 이벤트를 구독해서 등록된 IInputActor로 라우팅한다.
    /// </summary>
    public class PlayerInputReceiver : MonoBehaviour
    {
        public event Action<Vector2> MoveInputChanged;
        public event Action JumpPressed;
        public event Action JumpReleased;
        public event Action AttackPressed;
        public event Action RollPressed;
        public event Action BlockPressed;
        public event Action BlockReleased;
        public event Action SkillPressed;

        private void OnMove(InputValue value)
        {
            MoveInputChanged?.Invoke(value.Get<Vector2>());
        }

        private void OnJump(InputValue value)
        {
            if (value.isPressed)
            {
                JumpPressed?.Invoke();
            }
            else
            {
                JumpReleased?.Invoke();
            }
        }

        private void OnAttack(InputValue value)
        {
            AttackPressed?.Invoke();
        }

        private void OnRoll(InputValue value)
        {
            RollPressed?.Invoke();
        }

        private void OnBlock(InputValue value)
        {
            if (value.isPressed)
            {
                BlockPressed?.Invoke();
            }
            else
            {
                BlockReleased?.Invoke();
            }
        }

        private void OnSkill(InputValue value)
        {
            SkillPressed?.Invoke();
        }
    }
}
