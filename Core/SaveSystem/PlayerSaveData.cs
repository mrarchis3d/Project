using System;

namespace Project.Core.SaveSystem
{
    /// <summary>
    /// Todos los datos del jugador que se persisten entre sesiones.
    /// Esta clase viaja entre ISaveProvider local y el backend en Sprint 7.
    /// Añadir campos aquí a medida que crecen los sistemas.
    /// </summary>
    [Serializable]
    public class PlayerSaveData
    {
        // ── Progresión ────────────────────────────────────────────────────────
        public int    Level      = 1;
        public int    Experience = 0;
        public string ClassName  = "Adventurer";
        public string RelicId    = "";

        // ── Stats ─────────────────────────────────────────────────────────────
        public int CurrentHealth = 100;
        public int MaxHealth     = 100;

        // ── Posición ──────────────────────────────────────────────────────────
        public string LastScene = "World_Forest";
        public float  PosX      = 0f;
        public float  PosY      = 0f;
        public float  PosZ      = 0f;

        // ── Inventario (Sprint 2) ─────────────────────────────────────────────
        // public List<ItemSaveEntry> InventoryItems = new();
        // public EquipmentSaveData   Equipment      = new();

        // ── Metadatos ─────────────────────────────────────────────────────────
        public string SaveVersion  = "1.0";
        public long   LastSavedUtc = 0;
    }
}
