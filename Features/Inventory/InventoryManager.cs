using UnityEngine;
using Project.Data;

namespace Project.Features.Inventory
{
    /// <summary>
    /// MonoBehaviour fachada del inventario. Vive en el Player GameObject.
    /// Inicializa el proveedor y expone la API al resto de la escena.
    ///
    /// Sprint 7: cambiar proveedor a RemoteInventoryProvider aquí.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        [Header("Configuración")]
        [SerializeField] private int maxSlots = 30;

        private IInventoryProvider _provider;

        // Acceso estático para conveniencia (similar a GameManager.Instance)
        public static InventoryManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            // Sprint 7: aquí se asigna RemoteInventoryProvider
            _provider = new LocalInventoryProvider(maxSlots);
        }

        // ── API Pública ───────────────────────────────────────────────────────

        public ItemInstance[] GetItems()              => _provider.GetItems();
        public bool AddItem(ItemInstance item)        => _provider.AddItem(item);
        public bool RemoveItem(string instanceId)     => _provider.RemoveItem(instanceId);
        public bool HasSpace()                        => _provider.HasSpace();
        public int  MaxSlots                          => _provider.MaxSlots;

        // Expone el evento del provider para que la UI se suscriba
        public event System.Action OnInventoryChanged
        {
            add    => _provider.OnInventoryChanged += value;
            remove => _provider.OnInventoryChanged -= value;
        }
    }
}
