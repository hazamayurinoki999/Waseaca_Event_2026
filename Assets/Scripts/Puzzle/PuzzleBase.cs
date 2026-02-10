using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Puzzle
{
    /// <summary>
    /// 謎の基底クラス
    /// 全ての謎はこのクラスを継承
    /// </summary>
    public abstract class PuzzleBase : MonoBehaviour
    {
        [Header("謎の基本情報")]
        [SerializeField] protected PuzzleData puzzleData;
        
        public string PuzzleId => puzzleData?.puzzleId ?? "";
        public string DisplayName => puzzleData?.displayName ?? "";
        public string Question => puzzleData?.questionText ?? "";
        public PuzzleType Type => puzzleData?.type ?? PuzzleType.None;
        public PuzzleState State { get; protected set; } = PuzzleState.Locked;

        protected Core.FlagManager flagManager;
        protected NPC.HintSystem hintSystem;

        public event Action<PuzzleBase> OnPuzzleSolved;
        public event Action<PuzzleBase, string> OnPuzzleFailed; // puzzleId, 入力された答え

        protected virtual void Start()
        {
            flagManager = Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>();
            hintSystem = FindFirstObjectByType<NPC.HintSystem>();
            
            CheckUnlockConditions();
        }

        /// <summary>
        /// 解除条件をチェック
        /// </summary>
        public virtual void CheckUnlockConditions()
        {
            if (puzzleData == null) return;

            bool canUnlock = true;
            foreach (var condition in puzzleData.unlockConditions)
            {
                if (!CheckCondition(condition))
                {
                    canUnlock = false;
                    break;
                }
            }

            if (canUnlock && State == PuzzleState.Locked)
            {
                State = PuzzleState.Available;
                Debug.Log($"[Puzzle] {DisplayName}がアンロックされました");
            }
        }

        private bool CheckCondition(PuzzleUnlockCondition condition)
        {
            return condition.type switch
            {
                UnlockConditionType.FlagRequired => flagManager?.GetFlag(condition.targetId) ?? false,
                UnlockConditionType.ItemRequired => flagManager?.GetFlag($"item_{condition.targetId}") ?? false,
                UnlockConditionType.PuzzleSolved => flagManager?.GetFlag($"puzzle_completed_{condition.targetId}") ?? false,
                UnlockConditionType.Always => true,
                _ => false
            };
        }

        /// <summary>
        /// 謎に挑戦
        /// </summary>
        public virtual bool TryAnswer(string answer)
        {
            if (State != PuzzleState.Available)
            {
                Debug.Log($"[Puzzle] {DisplayName}は現在挑戦できません");
                return false;
            }

            if (ValidateAnswer(answer))
            {
                Solve();
                return true;
            }
            else
            {
                Fail(answer);
                return false;
            }
        }

        /// <summary>
        /// 答えを検証（派生クラスで実装）
        /// </summary>
        protected abstract bool ValidateAnswer(string answer);

        /// <summary>
        /// 謎を解決
        /// </summary>
        protected virtual void Solve()
        {
            State = PuzzleState.Solved;
            flagManager?.CompletePuzzle(PuzzleId);
            
            // 報酬を付与
            GrantRewards();
            
            OnPuzzleSolved?.Invoke(this);
            Debug.Log($"[Puzzle] {DisplayName}をクリア！");
        }

        /// <summary>
        /// 報酬を付与
        /// </summary>
        protected virtual void GrantRewards()
        {
            if (puzzleData == null) return;

            foreach (var reward in puzzleData.rewards)
            {
                switch (reward.type)
                {
                    case RewardType.Flag:
                        flagManager?.SetFlag(reward.rewardId, true);
                        break;
                    case RewardType.Item:
                        flagManager?.SetFlag($"item_{reward.rewardId}", true);
                        // アイテム追加UIをトリガー
                        break;
                    case RewardType.Key:
                        flagManager?.SetFlag($"key_{reward.rewardId}", true);
                        break;
                }
            }
        }

        /// <summary>
        /// 失敗処理
        /// </summary>
        protected virtual void Fail(string wrongAnswer)
        {
            flagManager?.RecordPuzzleAttempt(PuzzleId);
            OnPuzzleFailed?.Invoke(this, wrongAnswer);
            Debug.Log($"[Puzzle] {DisplayName}の回答'{wrongAnswer}'は不正解");
        }

        /// <summary>
        /// ヒントを表示可能か
        /// </summary>
        public bool CanShowHint()
        {
            int attempts = flagManager?.GetPuzzleAttempts(PuzzleId) ?? 0;
            return attempts >= 3 || 
                   (Core.GameManager.Instance?.GetComponentInChildren<Core.TimerSystem>()?.RemainingTime ?? float.MaxValue) <= 1200f;
        }
    }

    public enum PuzzleState
    {
        Locked,     // 未解除
        Available,  // 挑戦可能
        Solved      // 解決済み
    }

    public enum PuzzleType
    {
        None,
        Text,           // テキスト入力
        MultipleChoice, // 選択式
        Sequence,       // 順番
        Combination,    // 組み合わせ
        Math,           // 数学
        Language,       // 言語
        Memory          // 記憶
    }
}
