using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Features.Player
{
    /// <summary>
    /// Reads raw input from Unity's Input System and exposes it as simple properties.
    /// Never applies movement directly — that responsibility belongs to <see cref="PlayerMotor"/>.
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour
    {
        public Vector2 MoveInput     { get; private set; }
        public bool    JumpPressed   { get; private set; }
        public bool    AttackPressed { get; private set; }
        public bool    Skill1Pressed { get; private set; }
        public bool    Skill2Pressed { get; private set; }

        /// <summary>Camera rotation delta from the right stick or mouse drag.</summary>
        public Vector2 CameraRotate { get; private set; }

        /// <summary>Camera zoom delta. Positive = zoom in, negative = zoom out.</summary>
        public float CameraZoom { get; private set; }
        
        public bool DownHeld { get; private set; }
        public void OnMove(InputAction.CallbackContext ctx)
        {
            MoveInput = ctx.ReadValue<Vector2>();
            DownHeld = MoveInput.y < -0.5f;
        }
        public void OnJump(InputAction.CallbackContext ctx)         { if (ctx.started) JumpPressed   = true; }
        public void OnAttack(InputAction.CallbackContext ctx)       { if (ctx.started) AttackPressed = true; }
        public void OnSkill1(InputAction.CallbackContext ctx)       { if (ctx.started) Skill1Pressed = true; }
        public void OnSkill2(InputAction.CallbackContext ctx)       { if (ctx.started) Skill2Pressed = true; }
        public void OnCameraRotate(InputAction.CallbackContext ctx) => CameraRotate  = ctx.ReadValue<Vector2>();
        public void OnCameraZoom(InputAction.CallbackContext ctx)   => CameraZoom    = ctx.ReadValue<float>();

        public void ConsumeJump()    => JumpPressed   = false;
        public void ConsumeAttack()  => AttackPressed = false;
        public void ConsumeSkill1()  => Skill1Pressed = false;
        public void ConsumeSkill2()  => Skill2Pressed = false;
    }
}
