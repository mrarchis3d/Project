using UnityEngine;

namespace Project.Features.Dungeons
{
    /// <summary>
    /// Gestiona el estado de una dungeon instanciada.
    /// Sprint 7: esta instancia es creada y controlada por el servidor.
    ///
    /// Responsabilidades:
    /// - Controlar oleadas de enemigos
    /// - Verificar condiciones de victoria/derrota
    /// - Gestionar el temporizador de la dungeon
    /// - Proveer recompensas al completar
    /// </summary>
    public class DungeonManager : MonoBehaviour
    {
        [Header("Configuración")]
        [SerializeField] private string dungeonId   = "dungeon_forest_01";
        [SerializeField] private float  timeLimit   = 900f;  // 15 minutos
        [SerializeField] private int    totalWaves  = 3;

        private int   _currentWave    = 0;
        private float _remainingTime;
        private bool  _isActive       = false;

        public bool IsCompleted { get; private set; }
        public bool IsFailed    { get; private set; }

        // Eventos para que la UI pueda escuchar
        public event System.Action<int, int> OnWaveChanged;      // (current, total)
        public event System.Action<float>    OnTimerUpdated;     // remaining seconds
        public event System.Action           OnDungeonCompleted;
        public event System.Action           OnDungeonFailed;

        // ── Lifecycle ─────────────────────────────────────────────────────────

        public void StartDungeon()
        {
            _remainingTime = timeLimit;
            _currentWave   = 0;
            IsCompleted    = false;
            IsFailed       = false;
            _isActive      = true;

            Debug.Log($"[Dungeon] Iniciando: {dungeonId}");
            StartNextWave();
        }

        private void Update()
        {
            if (!_isActive || IsCompleted || IsFailed) return;

            _remainingTime -= Time.deltaTime;
            OnTimerUpdated?.Invoke(_remainingTime);

            if (_remainingTime <= 0f)
                FailDungeon();
        }

        // ── Waves ─────────────────────────────────────────────────────────────

        private void StartNextWave()
        {
            _currentWave++;
            OnWaveChanged?.Invoke(_currentWave, totalWaves);
            Debug.Log($"[Dungeon] Wave {_currentWave}/{totalWaves}");
            // TODO Sprint 7: solicitar al servidor que spawne los enemigos de esta wave
        }

        /// <summary>Llamado cuando todos los enemigos de la wave actual mueren.</summary>
        public void OnWaveCleared()
        {
            Debug.Log($"[Dungeon] Wave {_currentWave} completada.");

            if (_currentWave >= totalWaves)
                CompleteDungeon();
            else
                StartNextWave();
        }

        // ── Resultado ─────────────────────────────────────────────────────────

        private void CompleteDungeon()
        {
            _isActive   = false;
            IsCompleted = true;
            Debug.Log($"[Dungeon] ¡{dungeonId} completada!");
            OnDungeonCompleted?.Invoke();
            // TODO Sprint 7: notificar al servidor, recibir recompensas
        }

        private void FailDungeon()
        {
            _isActive = false;
            IsFailed  = true;
            Debug.Log($"[Dungeon] {dungeonId} fallida — tiempo agotado.");
            OnDungeonFailed?.Invoke();
        }
    }
}
