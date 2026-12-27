using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace InfiniteCity.Core {
    public sealed class GameSession : MonoBehaviour {
        public static GameSession Instance { get; private set; }
        public event Action<int> CashChanged;
        public event Action<int> WantedChanged;
        public int Cash { get; private set; }
        public int WantedLevel { get; private set; }
        public bool IsPaused { get; private set; }
        void Awake() {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this; DontDestroyOnLoad(gameObject);
        }
        public void AddCash(int amount) { Cash = Mathf.Max(0, Cash + amount); CashChanged?.Invoke(Cash); }
        public bool SpendCash(int amount) {
            if (amount < 0 || Cash < amount) return false;
            Cash -= amount; CashChanged?.Invoke(Cash); return true;
        }
        public void SetWanted(int level) {
            WantedLevel = Mathf.Clamp(level, 0, 5); WantedChanged?.Invoke(WantedLevel);
        }
        public void Pause(bool value) {
            IsPaused = value; Time.timeScale = value ? 0f : 1f;
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
        }
        void OnDestroy() { if (Instance == this) { Time.timeScale = 1f; Instance = null; } }
    }
}