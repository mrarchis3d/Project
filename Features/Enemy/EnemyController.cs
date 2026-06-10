using System;
using UnityEngine;
using Project.Data;
using Project.Shared;

namespace Project.Features.Enemy
{
    /// <summary>
    /// Manages health and identity for an enemy entity.
    /// Implements <see cref="IDamageable"/> and <see cref="IEntity"/>.
    /// </summary>
    [RequireComponent(typeof(EnemyAI))]
    public class EnemyController : MonoBehaviour, IDamageable, IEntity
    {
        [Header("Data")]
        [SerializeField] private EnemyData data;

        public string EntityId    { get; private set; }
        public string DisplayName => data != null ? data.EnemyName : "Enemy";

        public int  CurrentHealth { get; private set; }
        public int  MaxHealth     => data != null ? data.MaxHealth : 30;
        public bool IsAlive       => CurrentHealth > 0;

        public event Action<EnemyController> OnDied;

        private void Awake()
        {
            EntityId      = Guid.NewGuid().ToString();
            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(int damage)
        {
            Debug.Log($"Enemy A is taking damage: {damage}");
            if (!IsAlive) return;
            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            if (!IsAlive) Die();
        }

        /// <summary>Returns the enemy's data asset.</summary>
        public EnemyData GetData() => data;

        private void Die()
        {
            OnDied?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
