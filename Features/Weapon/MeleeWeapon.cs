using Project.Features.Combat;
using Project.Shared;
using UnityEngine;

namespace Project.Features.Weapon
{
    public class MeleeWeapon : MonoBehaviour, IWeapon
    {
        [SerializeField] private float attackRadius = 0.5f;
        [SerializeField] private float attackDistance = 1f;
        [SerializeField] private LayerMask enemyLayer;

        public void PerformAttack(
            IAttacker attacker,
            Vector3 origin,
            Vector3 direction)
        {
            Vector3 center =
                origin +
                direction * attackDistance;

            Collider[] hits =
                Physics.OverlapSphere(
                    center,
                    attackRadius,
                    enemyLayer);

            foreach (Collider hit in hits)
            {
                if (hit.TryGetComponent<IDamageable>(out IDamageable target))
                    CombatSystem.ApplyDamage(attacker, target);
            }
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            Vector3 center =
                transform.position +
                transform.right * attackDistance;

            Gizmos.DrawWireSphere(
                center,
                attackRadius);
        }
    }
}