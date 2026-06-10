namespace Project.Shared
{
    /// <summary>
    /// Defines a contract for any entity that can receive damage.
    /// Implemented by Player, Enemy, destructible objects, etc.
    /// </summary>
    public interface IDamageable
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        bool IsAlive { get; }

        /// <summary>
        /// Applies damage to this entity.
        /// </summary>
        /// <param name="damage">Raw damage amount before resistances.</param>
        void TakeDamage(int damage);
    }
}
