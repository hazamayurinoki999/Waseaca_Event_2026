using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Core
{
    /// <summary>
    /// ゲーム進行フラグとNPC好感度を管理
    /// </summary>
    public class FlagManager : MonoBehaviour
    {
        private Dictionary<string, bool> flags = new Dictionary<string, bool>();
        private Dictionary<string, int> npcFavorability = new Dictionary<string, int>();
        private Dictionary<string, int> puzzleAttempts = new Dictionary<string, int>();

        public event Action<string, bool> OnFlagChanged;
        public event Action<string, int> OnFavorabilityChanged;
        public event Action<string, int> OnPuzzleAttempt;

        #region フラグ管理

        /// <summary>
        /// フラグを設定
        /// </summary>
        public void SetFlag(string flagName, bool value = true)
        {
            flags[flagName] = value;
            OnFlagChanged?.Invoke(flagName, value);
            Debug.Log($"[Flag] {flagName} = {value}");
        }

        /// <summary>
        /// フラグを取得
        /// </summary>
        public bool GetFlag(string flagName)
        {
            return flags.TryGetValue(flagName, out bool value) && value;
        }

        /// <summary>
        /// 全フラグをリセット
        /// </summary>
        public void ResetAllFlags()
        {
            flags.Clear();
            npcFavorability.Clear();
            puzzleAttempts.Clear();
        }

        /// <summary>
        /// 全フラグを取得（セーブ用）
        /// </summary>
        public Dictionary<string, bool> GetAllFlags()
        {
            return new Dictionary<string, bool>(flags);
        }

        /// <summary>
        /// 全フラグを設定（ロード用）
        /// </summary>
        public void SetAllFlags(Dictionary<string, bool> loadedFlags)
        {
            if (loadedFlags == null) return;
            flags = new Dictionary<string, bool>(loadedFlags);
        }

        #endregion

        #region 好感度管理

        /// <summary>
        /// NPC好感度を加算
        /// </summary>
        public void AddFavorability(string npcId, int amount)
        {
            if (!npcFavorability.ContainsKey(npcId))
                npcFavorability[npcId] = 0;

            npcFavorability[npcId] = Mathf.Clamp(npcFavorability[npcId] + amount, 0, 100);
            OnFavorabilityChanged?.Invoke(npcId, npcFavorability[npcId]);
            Debug.Log($"[Favorability] {npcId}: {npcFavorability[npcId]}");
        }

        /// <summary>
        /// NPC好感度を取得
        /// </summary>
        public int GetFavorability(string npcId)
        {
            return npcFavorability.TryGetValue(npcId, out int value) ? value : 0;
        }

        #endregion

        #region 謎解き試行管理

        /// <summary>
        /// 謎解き試行回数を記録（誤答時）
        /// </summary>
        public void RecordPuzzleAttempt(string puzzleId)
        {
            if (!puzzleAttempts.ContainsKey(puzzleId))
                puzzleAttempts[puzzleId] = 0;

            puzzleAttempts[puzzleId]++;
            OnPuzzleAttempt?.Invoke(puzzleId, puzzleAttempts[puzzleId]);
            Debug.Log($"[Puzzle] {puzzleId} 試行回数: {puzzleAttempts[puzzleId]}");

            // 3回以上誤答で溝畑先生ヒント条件達成
            if (puzzleAttempts[puzzleId] >= 3)
            {
                SetFlag($"hint_available_{puzzleId}", true);
            }
        }

        /// <summary>
        /// 謎解き試行回数を取得
        /// </summary>
        public int GetPuzzleAttempts(string puzzleId)
        {
            return puzzleAttempts.TryGetValue(puzzleId, out int value) ? value : 0;
        }

        /// <summary>
        /// 謎解き完了を記録
        /// </summary>
        public void CompletePuzzle(string puzzleId)
        {
            SetFlag($"puzzle_completed_{puzzleId}", true);
            Debug.Log($"[Puzzle] {puzzleId} クリア！");
        }

        #endregion

        #region 詰み検出

        /// <summary>
        /// 詰み状態かどうかを判定
        /// </summary>
        public bool IsStuck(string puzzleId, float remainingTime)
        {
            int attempts = GetPuzzleAttempts(puzzleId);
            
            // 条件：5回以上誤答 OR 残り10分以下で3回以上誤答
            if (attempts >= 5) return true;
            if (remainingTime <= 600f && attempts >= 3) return true;
            
            return false;
        }

        #endregion
    }
}
