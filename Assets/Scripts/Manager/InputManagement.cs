using Actor;
using UnityEngine;

namespace Management
{
    public class InputManagement : BaseManagement
    {
        private IInputActor m_inputActor;
        private PlayerInputReceiver m_receiver;

        public override void Init()
        {
            m_receiver = Object.FindFirstObjectByType<PlayerInputReceiver>();
            if (m_receiver != null)
            {
                m_receiver.MoveInputChanged += HandleMoveInput;
                m_receiver.JumpPressed += HandleJump;
                m_receiver.JumpReleased += HandleJumpReleased;
                m_receiver.AttackPressed += HandleAttack;
                m_receiver.RollPressed += HandleRoll;
            }
        }

        public override void Update(float deltaTime) { }

        public override void Clear()
        {
            m_inputActor = null;
        }

        public override void Reset()
        {
            Clear();
        }

        public void RegisterInputActor(IInputActor inputActor)
        {
            m_inputActor = inputActor;
        }

        public void UnregisterInputActor(IInputActor inputActor)
        {
            if (m_inputActor == inputActor)
            {
                m_inputActor = null;
            }
        }

        private void HandleMoveInput(Vector2 value)
        {
            m_inputActor?.SetMoveInput(value);
        }

        private void HandleJump()
        {
            m_inputActor?.Jump();
        }

        private void HandleJumpReleased()
        {
            m_inputActor?.JumpCanceled();
        }

        private void HandleAttack()
        {
            m_inputActor?.Attack();
        }

        private void HandleRoll()
        {
            m_inputActor?.Roll();
        }
    }
}
