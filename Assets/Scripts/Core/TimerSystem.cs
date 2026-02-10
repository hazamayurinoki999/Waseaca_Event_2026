using System;
using UnityEngine;

namespace EscapeGame.Core
{
    /// <summary>
    /// 60分制限タイマーシステム
    /// 残り時間に応じたイベント発火機能付き
    /// </summary>
    public class TimerSystem : MonoBehaviour
    {
        public float RemainingTime { get; private set; }
        public bool IsRunning { get; private set; }
        
        public event Action<float> OnTimeUpdate;           // 毎フレーム更新
        public event Action OnTimeWarning20Min;            // 残り20分（溝畑先生条件）
        public event Action OnTimeWarning10Min;            // 残り10分
        public event Action OnTimeCritical5Min;            // 残り5分（浦先生条件）
        public event Action OnTimeUp;                      // 時間切れ

        [Header("警告設定")]
        [SerializeField] private float warningTime20Min = 20f * 60f;
        [SerializeField] private float warningTime10Min = 10f * 60f;
        [SerializeField] private float criticalTime5Min = 5f * 60f;

        private bool triggered20Min;
        private bool triggered10Min;
        private bool triggered5Min;

        private void Update()
        {
            if (!IsRunning) return;

            RemainingTime -= Time.deltaTime;
            OnTimeUpdate?.Invoke(RemainingTime);

            CheckTimeWarnings();

            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                IsRunning = false;
                OnTimeUp?.Invoke();
                GameManager.Instance?.EndGame(false);
            }
        }

        private void CheckTimeWarnings()
        {
            if (!triggered20Min && RemainingTime <= warningTime20Min)
            {
                triggered20Min = true;
                OnTimeWarning20Min?.Invoke();
                Debug.Log("[Timer] 残り20分 - 溝畑先生出現条件達成");
            }

            if (!triggered10Min && RemainingTime <= warningTime10Min)
            {
                triggered10Min = true;
                OnTimeWarning10Min?.Invoke();
                Debug.Log("[Timer] 残り10分 - 緊迫感演出開始");
            }

            if (!triggered5Min && RemainingTime <= criticalTime5Min)
            {
                triggered5Min = true;
                OnTimeCritical5Min?.Invoke();
                Debug.Log("[Timer] 残り5分 - 浦先生最終救済可能");
            }
        }

        /// <summary>
        /// タイマー開始
        /// </summary>
        public void StartTimer(float duration)
        {
            RemainingTime = duration;
            IsRunning = true;
            ResetTriggers();
        }

        /// <summary>
        /// タイマー一時停止（会話中など）
        /// </summary>
        public void PauseTimer()
        {
            IsRunning = false;
        }

        /// <summary>
        /// タイマー再開
        /// </summary>
        public void ResumeTimer()
        {
            IsRunning = true;
        }

        /// <summary>
        /// タイマー停止
        /// </summary>
        public void StopTimer()
        {
            IsRunning = false;
        }

        /// <summary>
        /// 残り時間を設定（ロード時用）
        /// </summary>
        public void SetRemainingTime(float time)
        {
            RemainingTime = time;
            ResetTriggers();
            
            // 既に経過した警告は再トリガーしない
            if (RemainingTime <= warningTime20Min) triggered20Min = true;
            if (RemainingTime <= warningTime10Min) triggered10Min = true;
            if (RemainingTime <= criticalTime5Min) triggered5Min = true;
        }

        private void ResetTriggers()
        {
            triggered20Min = false;
            triggered10Min = false;
            triggered5Min = false;
        }

        /// <summary>
        /// フォーマット済み時間文字列を取得
        /// </summary>
        public string GetFormattedTime()
        {
            int minutes = Mathf.FloorToInt(RemainingTime / 60f);
            int seconds = Mathf.FloorToInt(RemainingTime % 60f);
            return $"{minutes:00}:{seconds:00}";
        }

        /// <summary>
        /// 残り時間の割合（0-1）を取得
        /// </summary>
        public float GetTimeRatio(float totalDuration = 3600f)
        {
            return Mathf.Clamp01(RemainingTime / totalDuration);
        }
    }
}
