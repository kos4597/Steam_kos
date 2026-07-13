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
    }
}
