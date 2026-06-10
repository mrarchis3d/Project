using System;
using System.Collections.Generic;
using UnityEngine;
using Project.Data;

namespace Project.Features.Inventory
{
    /// <summary>
    /// Implementación local de IInventoryProvider.
    /// Almacena ítems en memoria durante la sesión.
    /// Sprint 9: SaveSystem serializa y restaura esta lista.
    /// Sprint 7: reemplazar por RemoteInventoryProvider.
    /// </summary>
    public class LocalInventoryProvider : IInventoryProvider
    {
        private readonly List<ItemInstance> _items = new();
        private readonly int _maxSlots;

        public int MaxSlots => _maxSlots;
        public event Action OnInventoryChanged;

        public LocalInventoryProvider(int maxSlots = 30)
        {
            _maxSlots = maxSlots;
        }

        public ItemInstance[] GetItems() => _items.ToArray();

        public bool AddItem(ItemInstance item)
        {
            if (!HasSpace())
            {
                Debug.LogWarning("[Inventory] Inventario lleno.");
                return false;
            }

            // Stackear si es stackable (consumibles y materiales)
            if (item.Data.Type is ItemType.Consumable or ItemType.Material)
            {
                var existing = _items.Find(i => i.ItemId == item.ItemId);
                if (existing != null)
                {
                    existing.Quantity += item.Quantity;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }

            _items.Add(item);
            OnInventoryChanged?.Invoke();
            Debug.Log($"[Inventory] Agregado: {item.ItemName} x{item.Quantity}");
            return true;
        }

        public bool RemoveItem(string instanceId)
        {
            var item = _items.Find(i => i.InstanceId == instanceId);
            if (item == null) return false;

            _items.Remove(item);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool HasSpace() => _items.Count < _maxSlots;
    }
}
