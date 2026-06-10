using Project.Shared;
using UnityEngine;

namespace Project.Features.Weapon
{
    public interface IWeapon
    {
        void PerformAttack(IAttacker attacker, Vector3 origin, Vector3 direction);
    }
}