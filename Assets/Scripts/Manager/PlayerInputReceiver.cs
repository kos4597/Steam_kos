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

        private void OnMove(InputValue value)
        {
            MoveInputChanged?.Invoke(value.Get<Vector2>());
        }
    }
}
