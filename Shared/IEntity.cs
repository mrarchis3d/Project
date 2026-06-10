namespace Project.Shared
{
    /// <summary>
    /// Base contract for all game entities (Player, Enemy, NPC).
    /// Provides a stable identity that survives network synchronization in Sprint 7.
    /// </summary>
    public interface IEntity
    {
        /// <summary>
        /// Stable unique identifier for this entity.
        /// Local: generated on spawn (e.g., GUID or incremental ID).
        /// Network (Sprint 7): assigned by the server.
        /// </summary>
        string EntityId { get; }

        /// <summary>Display name shown in UI and logs.</summary>
        string DisplayName { get; }
    }
}
