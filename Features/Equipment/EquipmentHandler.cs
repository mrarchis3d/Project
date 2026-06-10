using UnityEngine;
using Project.Data;
using Project.Features.Inventory;

namespace Project.Features.Equipment
{
    /// <summary>
    /// Gestiona el equipamiento activo del jugador.
    /// Referencia ítems por EquipmentSlotType → ItemInstance.
    /// Sprint 2: aplicar stats del ítem equipado al StatsHandler del Player.
    /// </summary>
    public class EquipmentHandler : MonoBehaviour
    {
        // Un slot por tipo de equipamiento
        private ItemInstance _weapon;
        private ItemInstance _helmet;
        private ItemInstance _armor;
        private ItemInstance _accessory;

        public event System.Action OnEquipmentChanged;

        // ── API Pública ───────────────────────────────────────────────────────

        public bool Equip(ItemInstance item)
        {
            if (item?.Data == null) return false;

            switch (item.Data.EquipSlot)
            {
                case EquipmentSlotType.Weapon:    Unequip(EquipmentSlotType.Weapon);    _weapon    = item; break;
                case EquipmentSlotType.Helmet:    Unequip(EquipmentSlotType.Helmet);    _helmet    = item; break;
                case EquipmentSlotType.Armor:     Unequip(EquipmentSlotType.Armor);     _armor     = item; break;
                case EquipmentSlotType.Accessory: Unequip(EquipmentSlotType.Accessory); _accessory = item; break;
                default:
                    Debug.LogWarning($"[Equipment] {item.ItemName} no tiene slot de equipo válido.");
                    return false;
            }

            Debug.Log($"[Equipment] Equipado: {item.ItemName} en {item.Data.EquipSlot}");
            OnEquipmentChanged?.Invoke();
            return true;
        }

        public ItemInstance Unequip(EquipmentSlotType slot)
        {
            ItemInstance removed = GetEquipped(slot);
            switch (slot)
            {
                case EquipmentSlotType.Weapon:    _weapon    = null; break;
                case EquipmentSlotType.Helmet:    _helmet    = null; break;
                case EquipmentSlotType.Armor:     _armor     = null; break;
                case EquipmentSlotType.Accessory: _accessory = null; break;
            }
            if (removed != null) OnEquipmentChanged?.Invoke();
            return removed;
        }

        public ItemInstance GetEquipped(EquipmentSlotType slot) => slot switch
        {
            EquipmentSlotType.Weapon    => _weapon,
            EquipmentSlotType.Helmet    => _helmet,
            EquipmentSlotType.Armor     => _armor,
            EquipmentSlotType.Accessory => _accessory,
            _                           => null
        };

        /// <summary>Suma total de AttackBonus de todos los ítems equipados.</summary>
        public int GetTotalAttackBonus()  =>
            (_weapon?.Data.AttackBonus ?? 0) + (_accessory?.Data.AttackBonus ?? 0);

        /// <summary>Suma total de DefenseBonus de todos los ítems equipados.</summary>
        public int GetTotalDefenseBonus() =>
            (_helmet?.Data.DefenseBonus ?? 0) + (_armor?.Data.DefenseBonus ?? 0) + (_accessory?.Data.DefenseBonus ?? 0);
    }
}
