using Project.Features.Combat;
using Project.Shared;
using UnityEngine;

public class PlayerCombatHandler : MonoBehaviour, IAttacker
{
    [Header("Attack")]
    [SerializeField] private int baseAttackPower = 10;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Debug")]
    [SerializeField] private bool showAttackGizmo = true;

    public int AttackPower => baseAttackPower;

    public void PerformAttack(Vector3 origin, Vector3 direction)
    {
        Vector3 center = origin + direction * (attackRange * 0.5f);

        Collider[] hits = Physics.OverlapSphere(
            center,
            attackRange,
            enemyLayer);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent<IDamageable>(out IDamageable target))
                CombatSystem.ApplyDamage(this, target);
        }
    }

    private void OnDrawGizmos()
    {
        if (!showAttackGizmo)
            return;

        Vector3 direction = Vector3.right;

        Vector3 center =
            transform.position +
            direction * (attackRange * 0.5f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, attackRange);
    }
}