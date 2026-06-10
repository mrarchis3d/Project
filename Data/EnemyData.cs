using UnityEngine;

namespace Project.Data
{
    /// <summary>
    /// ScriptableObject that defines an enemy's base configuration.
    /// Create instances via: Assets → Create → PlatformGame → Enemy Data
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "PlatformGame/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        public string EnemyName = "Slime";

        [Header("Stats")]
        public int   MaxHealth   = 30;
        public int   AttackPower = 5;
        public float MoveSpeed   = 2.5f;

        [Header("AI")]
        public float DetectionRadius  = 8f;
        public float AttackRadius     = 1.5f;
        public float PatrolRadius     = 5f;
        public float AttackCooldown   = 1.5f;

        [Header("Rewards")]
        public int ExperienceReward = 10;
        public int GoldReward       = 5;
    }
}
