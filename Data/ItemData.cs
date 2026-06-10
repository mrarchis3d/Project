using UnityEngine;

namespace Project.Data
{
    /// <summary>
    /// Define los atributos base de un ítem del juego.
    /// Crear via: Assets → Create → PlatformGame → Item Data
    ///
    /// Rareza, tipo, stats y efectos especiales.
    /// Los ítems instanciados en el inventario usan ItemInstance
    /// que referencia este ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "ItemData", menuName = "PlatformGame/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("Identidad")]
        public string ItemId   = "item_001";
        public string ItemName = "Espada de Madera";
        [TextArea] public string Description = "";
        public Sprite Icon;

        [Header("Clasificación")]
        public ItemType   Type   = ItemType.Weapon;
        public ItemRarity Rarity = ItemRarity.Common;

        [Header("Stats Base")]
        public int AttackBonus  = 0;
        public int DefenseBonus = 0;
        public int HealthBonus  = 0;

        [Header("Equipamiento")]
        public EquipmentSlotType EquipSlot = EquipmentSlotType.None;

        [Header("Economía")]
        public int SellPrice = 10;
        public int BuyPrice  = 20;

        [Header("Set (Sprint 3+)")]
        public string SetId = "";   // vacío = no pertenece a ningún set
    }

    public enum ItemType
    {
        Weapon,
        Helmet,
        Armor,
        Accessory,
        Consumable,
        Material,
        Quest
    }

    public enum ItemRarity
    {
        Common,
        Rare,
        Epic,
        Legendary,
        Mythic
    }

    public enum EquipmentSlotType
    {
        None,
        Weapon,
        Helmet,
        Armor,
        Accessory
    }
}
