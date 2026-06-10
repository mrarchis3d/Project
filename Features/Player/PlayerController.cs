using System;
using UnityEngine;
using Project.Shared;

namespace Project.Features.Player
{
    /// <summary>
    /// Orchestrates the player by wiring Input → Motor → Combat → Animation → Camera.
    /// Implements <see cref="IDamageable"/> and <see cref="IEntity"/>.
    /// </summary>
    [RequireComponent(typeof(PlayerInputHandler))]
    [RequireComponent(typeof(PlayerMotor))]
    [RequireComponent(typeof(PlayerCombatHandler))]
    [RequireComponent(typeof(PlayerAnimationController))]
    public class PlayerController : MonoBehaviour, IDamageable, IEntity
    {
        [Header("Stats")]
        [SerializeField] private int maxHealth = 100;

        public string EntityId    { get; private set; }
        public string DisplayName => "Player";

        public int  CurrentHealth { get; private set; }
        public int  MaxHealth     => maxHealth;
        public bool IsAlive       => CurrentHealth > 0;

        public event Action<int, int> OnHealthChanged;
        public event Action           OnDied;

        private PlayerInputHandler        _input;
        private PlayerMotor               _motor;
        private PlayerCombatHandler       _combat;
        private PlayerAnimationController _anim;

        private void Awake()
        {
            _input  = GetComponent<PlayerInputHandler>();
            _motor  = GetComponent<PlayerMotor>();
            _combat = GetComponent<PlayerCombatHandler>();
            _anim   = GetComponent<PlayerAnimationController>();

            EntityId      = Guid.NewGuid().ToString();
            CurrentHealth = maxHealth;
        }

        private void Update()
        {
            if (!IsAlive) return;

            HandleMovement();
            HandleJump();
            HandleAttack();
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive) return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            _anim.TriggerHurt();

            if (!IsAlive) Die();
        }

        public void Heal(int amount)
        {
            if (!IsAlive) return;
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        private void HandleMovement()
        {
            _motor.Move(_input.MoveInput);
    
            if (_anim)
            {
                _anim.UpdateMovement(_motor.MovementSpeed);
            }
        }
        private void HandleJump()
        {
            if (!_input.JumpPressed)
                return;

            if (_input.DownHeld)
            {
                _motor.DropThroughPlatform();
            }
            else
            {
                _motor.Jump();
            }

            _input.ConsumeJump();
        }

        private void HandleAttack()
        {
            if (!_input.AttackPressed) return;
            _combat.PerformAttack(transform.position, _motor.FacingDirection);
            _anim.TriggerAttack();
            _input.ConsumeAttack();
        }

        private void Die()
        {
            _anim.TriggerDeath();
            OnDied?.Invoke();
        }
    }
}
