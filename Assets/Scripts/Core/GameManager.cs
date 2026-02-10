using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EscapeGame.Core
{
    /// <summary>
    /// ゲーム全体を管理するシングルトンクラス
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("ゲーム設定")]
        [SerializeField] private float gameDurationMinutes = 60f;
        
        [Header("システム参照")]
        [SerializeField] private TimerSystem timerSystem;
        [SerializeField] private FlagManager flagManager;
        [SerializeField] private SaveLoadSystem saveLoadSystem;

        public event Action OnGameStart;
        public event Action OnGamePause;
        public event Action OnGameResume;
        public event Action<bool> OnGameEnd; // true = クリア, false = 失敗

        public GameState CurrentState { get; private set; } = GameState.Title;
        public bool IsPaused => CurrentState == GameState.Paused;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeSystems();
        }

        private void InitializeSystems()
        {
            // 各システムの初期化
            if (timerSystem == null)
                timerSystem = GetComponentInChildren<TimerSystem>();
            if (flagManager == null)
                flagManager = GetComponentInChildren<FlagManager>();
            if (saveLoadSystem == null)
                saveLoadSystem = GetComponentInChildren<SaveLoadSystem>();
        }

        /// <summary>
        /// 新規ゲーム開始
        /// </summary>
        public void StartNewGame()
        {
            CurrentState = GameState.Playing;
            flagManager?.ResetAllFlags();
            timerSystem?.StartTimer(gameDurationMinutes * 60f);
            OnGameStart?.Invoke();
            
            SceneManager.LoadScene("MainGame");
        }

        /// <summary>
        /// ゲームを一時停止（会話中など）
        /// </summary>
        public void PauseGame()
        {
            if (CurrentState != GameState.Playing) return;
            
            CurrentState = GameState.Paused;
            timerSystem?.PauseTimer();
            OnGamePause?.Invoke();
        }

        /// <summary>
        /// ゲーム再開
        /// </summary>
        public void ResumeGame()
        {
            if (CurrentState != GameState.Paused) return;
            
            CurrentState = GameState.Playing;
            timerSystem?.ResumeTimer();
            OnGameResume?.Invoke();
        }

        /// <summary>
        /// ゲーム終了（クリアまたは失敗）
        /// </summary>
        public void EndGame(bool isCleared)
        {
            CurrentState = isCleared ? GameState.Cleared : GameState.Failed;
            timerSystem?.StopTimer();
            OnGameEnd?.Invoke(isCleared);
            
            string endScene = isCleared ? "ClearEnding" : "FailEnding";
            SceneManager.LoadScene(endScene);
        }

        /// <summary>
        /// ゲームをセーブ
        /// </summary>
        public void SaveGame()
        {
            var saveData = new GameSaveData
            {
                RemainingTime = timerSystem?.RemainingTime ?? 0f,
                Flags = flagManager?.GetAllFlags(),
                CurrentScene = SceneManager.GetActiveScene().name,
                SaveTime = DateTime.Now
            };
            saveLoadSystem?.Save(saveData);
        }

        /// <summary>
        /// ゲームをロード
        /// </summary>
        public void LoadGame()
        {
            var saveData = saveLoadSystem?.Load();
            if (saveData == null) return;

            flagManager?.SetAllFlags(saveData.Flags);
            timerSystem?.SetRemainingTime(saveData.RemainingTime);
            CurrentState = GameState.Playing;
            
            SceneManager.LoadScene(saveData.CurrentScene);
        }

        /// <summary>
        /// セーブデータが存在するか
        /// </summary>
        public bool HasSaveData()
        {
            return saveLoadSystem?.HasSaveData() ?? false;
        }
    }

    public enum GameState
    {
        Title,
        Playing,
        Paused,
        Cleared,
        Failed
    }
}
