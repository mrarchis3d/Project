using UnityEngine;
using Project.Data;
using Project.Features.Inventory;

namespace Project.Features.Loot
{
    /// <summary>
    /// Genera drops en el mundo cuando un enemigo muere.
    /// Attach al prefab del enemigo junto a EnemyController.
    ///
    /// Sprint 2: el LootDropper crea pickups físicos en el mundo.
    /// Por ahora agrega ítems directamente al inventario para simplificar.
    /// </summary>
    public class LootDropper : MonoBehaviour
    {
        [Header("Loot")]
        [SerializeField] private LootTable lootTable;

        /// <summary>
        /// Evalúa la LootTable y entrega los ítems al inventario del jugador.
        /// Llamado por EnemyController.OnDied.
        /// </summary>
        public void DropLoot(Vector3 position)
        {
            if (lootTable == null) return;

            ItemData[] drops = lootTable.Roll();
            if (drops.Length == 0)
            {
                Debug.Log("[Loot] Sin drops esta vez.");
                return;
            }

            foreach (var itemData in drops)
            {
                if (itemData == null) continue;

                var instance = new ItemInstance(itemData);

                // Sprint 2: instanciar prefab de pickup en `position`
                // Por ahora lo metemos directo al inventario
                if (InventoryManager.Instance != null)
                {
                    InventoryManager.Instance.AddItem(instance);
                    Debug.Log($"[Loot] Drop: {itemData.ItemName}");
                }
            }
        }
    }
}
