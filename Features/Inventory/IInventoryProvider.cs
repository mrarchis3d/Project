using System;
using Project.Data;

namespace Project.Features.Inventory
{
    /// <summary>
    /// Contrato para el sistema de inventario.
    ///
    /// Sprint 2   → LocalInventoryProvider (lista en memoria + save)
    /// Sprint 7+  → RemoteInventoryProvider (sincronización con servidor)
    ///
    /// Todos los sistemas consumen esta interfaz, nunca la implementación.
    /// </summary>
    public interface IInventoryProvider
    {
        /// <summary>Retorna todos los ítems actuales del inventario.</summary>
        ItemInstance[] GetItems();

        /// <summary>Agrega un ítem. Retorna false si el inventario está lleno.</summary>
        bool AddItem(ItemInstance item);

        /// <summary>Elimina un ítem por su instanceId.</summary>
        bool RemoveItem(string instanceId);

        /// <summary>Verifica si hay espacio disponible.</summary>
        bool HasSpace();

        /// <summary>Capacidad máxima de slots.</summary>
        int MaxSlots { get; }

        // Evento: cualquier sistema puede escuchar cambios sin acoplarse
        event Action OnInventoryChanged;
    }
}
