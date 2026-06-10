using System;
using System.IO;
using UnityEngine;

namespace Project.Core.SaveSystem
{
    /// <summary>
    /// Implementación local de ISaveProvider.
    /// Serializa PlayerSaveData a JSON y lo guarda en Application.persistentDataPath.
    ///
    /// En Sprint 7, se crea RemoteSaveProvider implementando la misma interfaz.
    /// SaveSystem.Provider = new RemoteSaveProvider(apiUrl, token);
    /// </summary>
    public class LocalSaveProvider : ISaveProvider
    {
        private const string FileName = "player_save.json";
        private string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public void Save(PlayerSaveData data)
        {
            data.LastSavedUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(FilePath, json);
            Debug.Log($"[SaveProvider] Saved to: {FilePath}");
        }

        public PlayerSaveData Load()
        {
            if (!HasSave()) return null;

            string json = File.ReadAllText(FilePath);
            var data = JsonUtility.FromJson<PlayerSaveData>(json);
            Debug.Log($"[SaveProvider] Loaded save (v{data.SaveVersion}).");
            return data;
        }

        public bool HasSave() => File.Exists(FilePath);

        public void DeleteSave()
        {
            if (HasSave())
            {
                File.Delete(FilePath);
                Debug.Log("[SaveProvider] Save deleted.");
            }
        }
    }
}
