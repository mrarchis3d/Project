
using Project.Shared;
using UnityEngine;

namespace Project.Features.Weapon
{
    public class BowWeapon : MonoBehaviour, IWeapon
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform spawnPoint;

        public void PerformAttack(
            IAttacker attacker,
            Vector3 origin,
            Vector3 direction)
        {
            Projectile projectile =
                Instantiate(
                    projectilePrefab,
                    spawnPoint.position,
                    Quaternion.identity);

            projectile.Initialize(attacker, direction);
        }
    }
}
