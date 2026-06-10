using UnityEngine;

namespace Project.Features.Player
{
    /// <summary>
    /// Processes and dispatches locomotion metrics and physical state changes directly to the visual state machine.
    /// Utilizes cached integer representations of parameter names to maximize frame execution performance.
    /// </summary>
    public class PlayerAnimationController : MonoBehaviour
    {
        private static readonly int HashSpeed = Animator.StringToHash("Speed");
        private static readonly int HashAttack = Animator.StringToHash("IsAttacking");
        private static readonly int HashHurt = Animator.StringToHash("Hurt");
        private static readonly int HashDie = Animator.StringToHash("Die");

        [Header("Locomotion Tuning")]
        [SerializeField] private float speedDampTime = 0.1f;

        private Animator _animator;
        private bool _isInitialized;

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>(includeInactive: true);

            if (_animator == null)
            {
                Debug.LogError($"[PlayerAnimationController] Target Animator component is absent from '{gameObject.name}' or its children.", this);
                return;
            }

            if (_animator.runtimeAnimatorController == null)
            {
                Debug.LogError($"[PlayerAnimationController] No asset instance assigned to the runtime field on '{_animator.gameObject.name}'.", _animator.gameObject);
                return;
            }

            _isInitialized = true;
        }

        /// <summary>
        /// Updates the internal movement velocity variable used to blend between the passive Idle state and the active Walk state.
        /// </summary>
        /// <param name="movementMagnitude">The raw scalar velocity magnitude extracted from the physics system handler.</param>
        public void UpdateMovement(float movementMagnitude)
        {
            if (!_isInitialized) return;

            _animator.SetFloat(HashSpeed, movementMagnitude, speedDampTime, Time.deltaTime);
        }

        /// <summary>
        /// Executes the immediate physical weapon swing state sequence.
        /// </summary>
        public void TriggerAttack()
        {
            if (_isInitialized)
            {
                _animator.SetTrigger(HashAttack);
            }
        }

        /// <summary>
        /// Intercepts current actions to play the impact hit recoil sequence.
        /// </summary>
        public void TriggerHurt()
        {
            if (_isInitialized)
            {
                _animator.SetTrigger(HashHurt);
            }
        }

        /// <summary>
        /// Clears active action registers and commands the immediate transition into the terminal death state sequence.
        /// </summary>
        public void TriggerDeath()
        {
            if (!_isInitialized) return;

            _animator.SetTrigger(HashDie);
            _animator.ResetTrigger(HashAttack);
        }
    }
}