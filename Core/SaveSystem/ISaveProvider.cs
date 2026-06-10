namespace Project.Core.SaveSystem
{
    /// <summary>
    /// Contrato para persistencia de datos del jugador.
    ///
    /// Implementaciones:
    ///   Sprint 1-6 → LocalSaveProvider  (JSON en disco, PlayerPrefs)
    ///   Sprint 7+  → RemoteSaveProvider (API REST / backend)
    ///
    /// Todos los sistemas que necesiten guardar/cargar datos
    /// hablan con esta interfaz, NUNCA con la implementación directamente.
    /// </summary>
    public interface ISaveProvider
    {
        /// <summary>Guarda los datos del jugador.</summary>
        void Save(PlayerSaveData data);

        /// <summary>Carga los datos del jugador. Retorna null si no existe save.</summary>
        PlayerSaveData Load();

        /// <summary>Verifica si existe un save guardado.</summary>
        bool HasSave();

        /// <summary>Borra el save (usado en "Nueva Partida").</summary>
        void DeleteSave();
    }
}
