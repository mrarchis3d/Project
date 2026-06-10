using System;
using Project.Data;

namespace Project.Features.Inventory
{
    /// <summary>
    /// Representa una copia concreta de un ítem en el inventario del jugador.
    /// Múltiples instancias pueden referenciar el mismo ItemData.
    ///
    /// Ejemplo: 3 Espadas de Madera = 3 ItemInstance con el mismo ItemData.
    ///
    /// En Sprint 7, este objeto se serializa y sincroniza con el servidor.
    /// </summary>
    [Serializable]
    public class ItemInstance
    {
        /// <summary>ID único de esta instancia (no del ítem base).</summary>
        public string InstanceId;

        /// <summary>Blueprint del ítem (ScriptableObject).</summary>
        public ItemData Data;

        /// <summary>Cantidad (para stackables como materiales y consumibles).</summary>
        public int Quantity = 1;

        // Propiedades convenientes que delegan a Data
        public string ItemId   => Data?.ItemId;
        public string ItemName => Data?.ItemName;
        public bool   IsValid  => Data != null;

        public ItemInstance(ItemData data, int quantity = 1)
        {
            InstanceId = Guid.NewGuid().ToString();
            Data       = data;
            Quantity   = quantity;
        }
    }
}
