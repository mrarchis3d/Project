using UnityEngine;

namespace Project.Core.SaveSystem
{
    /// <summary>
    /// Fachada estática para el sistema de guardado.
    /// Inicializado por GameManager en Awake con LocalSaveProvider.
    ///
    /// En Sprint 7:
    ///   SaveSystem.Provider = new RemoteSaveProvider(url, token);
    ///
    /// Uso desde cualquier sistema:
    ///   SaveSystem.Save(myData);
    ///   var data = SaveSystem.Load();
    /// </summary>
    public static class SaveSystem
    {
        private static ISaveProvider _provider;

        /// <summary>
        /// Proveedor activo. Se puede reemplazar en cualquier momento.
        /// Por defecto se inicializa con LocalSaveProvider.
        /// </summary>
        public static ISaveProvider Provider
        {
            get
            {
                if (_provider == null)
                {
                    Debug.LogWarning("[SaveSystem] Provider not set. Using LocalSaveProvider as fallback.");
                    _provider = new LocalSaveProvider();
                }
                return _provider;
            }
            set => _provider = value;
        }

        // ── API Pública ───────────────────────────────────────────────────────

        public static void Save(PlayerSaveData data)   => Provider.Save(data);
        public static PlayerSaveData Load()            => Provider.Load();
        public static bool HasSave()                   => Provider.HasSave();
        public static void DeleteSave()                => Provider.DeleteSave();
    }
}
