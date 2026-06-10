using Project.Features.Combat;
using Project.Shared;
using UnityEngine;

namespace Project.Features.Weapon
{ 
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 10f;

        private IAttacker _attacker;
        private Vector3 _direction;

        public void Initialize(
            IAttacker attacker,
            Vector3 direction)
        {
            _attacker = attacker;
            _direction = direction.normalized;
        }

        private void Update()
        {
            transform.position +=
                _direction *
                speed *
                Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IDamageable>(
                    out var damageable))
            {
                CombatSystem.ApplyDamage(
                    _attacker,
                    damageable);

                Destroy(gameObject);
            }
        }

        private void OnDrawGizmos()
        {
            SphereCollider col =
                GetComponent<SphereCollider>();

            if (col == null)
                return;

            Gizmos.color = Color.cyan;

            Gizmos.DrawWireSphere(
                transform.position + col.center,
                col.radius);
        }
    }
}