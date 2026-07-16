using UnityEngine;

namespace Actor
{
    public interface IInputActor
    {
        void SetMoveInput(Vector2 input);
        void Jump();
        void JumpCanceled();
        void Attack();
        void Roll();
        void Block();
        void BlockCanceled();
        void UseSkill();
    }
}
