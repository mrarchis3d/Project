using UnityEngine;
using Project.Data;

namespace Project.Features.Loot
{
    /// <summary>
    /// ScriptableObject que define qué ítems puede dropear una fuente (enemigo, cofre, boss).
    /// Cada entrada tiene un ítem y su probabilidad de drop.
    /// Crear via: Assets → Create → PlatformGame → Loot Table
    /// </summary>
    [CreateAssetMenu(fileName = "LootTable", menuName = "PlatformGame/Loot Table")]
    public class LootTable : ScriptableObject
    {
        [System.Serializable]
        public class LootEntry
        {
            public ItemData Item;
            [Range(0f, 1f)] public float DropChance = 0.5f;
            public int MinQuantity = 1;
            public int MaxQuantity = 1;
        }

        [Header("Drops")]
        public LootEntry[] Entries;

        [Header("Garantizados")]
        [Tooltip("Ítems que siempre dropean (boss rewards, dungeon rewards).")]
        public ItemData[] GuaranteedDrops;

        /// <summary>
        /// Evalúa la tabla y retorna los ítems que dropearon esta vez.
        /// </summary>
        public ItemData[] Roll()
        {
            var result = new System.Collections.Generic.List<ItemData>();

            // Drops garantizados primero
            if (GuaranteedDrops != null)
                result.AddRange(GuaranteedDrops);

            // Drops por probabilidad
            if (Entries == null) return result.ToArray();

            foreach (var entry in Entries)
            {
                if (entry.Item == null) continue;
                if (Random.value <= entry.DropChance)
                    result.Add(entry.Item);
            }

            return result.ToArray();
        }
    }
}
