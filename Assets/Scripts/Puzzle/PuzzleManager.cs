using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EscapeGame.Puzzle
{
    /// <summary>
    /// 謎の並列進行管理（最大3系統）
    /// </summary>
    public class PuzzleManager : MonoBehaviour
    {
        [Header("設定")]
        [SerializeField] private int maxParallelGroups = 3;
        
        private Dictionary<string, PuzzleBase> allPuzzles = new Dictionary<string, PuzzleBase>();
        private Dictionary<int, List<PuzzleBase>> puzzleGroups = new Dictionary<int, List<PuzzleBase>>();

        public event Action<PuzzleBase> OnAnyPuzzleSolved;
        public event Action OnAllPuzzlesSolved;

        private void Start()
        {
            // シーン内の全ての謎を収集
            var puzzles = FindObjectsOfType<PuzzleBase>();
            foreach (var puzzle in puzzles)
            {
                RegisterPuzzle(puzzle);
            }
        }

        /// <summary>
        /// 謎を登録
        /// </summary>
        public void RegisterPuzzle(PuzzleBase puzzle)
        {
            if (puzzle == null || string.IsNullOrEmpty(puzzle.PuzzleId)) return;

            allPuzzles[puzzle.PuzzleId] = puzzle;
            puzzle.OnPuzzleSolved += HandlePuzzleSolved;

            // グループに追加
            var data = puzzle.GetType()
                .GetField("puzzleData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .GetValue(puzzle) as PuzzleData;
            
            int group = data?.parallelGroup ?? 0;
            group = Mathf.Clamp(group, 0, maxParallelGroups - 1);

            if (!puzzleGroups.ContainsKey(group))
            {
                puzzleGroups[group] = new List<PuzzleBase>();
            }
            puzzleGroups[group].Add(puzzle);
        }

        private void HandlePuzzleSolved(PuzzleBase puzzle)
        {
            OnAnyPuzzleSolved?.Invoke(puzzle);
            
            // 全謎クリアチェック
            if (AreAllPuzzlesSolved())
            {
                OnAllPuzzlesSolved?.Invoke();
                Core.GameManager.Instance?.EndGame(true);
            }
        }

        /// <summary>
        /// 全ての必須謎がクリアされたか
        /// </summary>
        public bool AreAllPuzzlesSolved()
        {
            return allPuzzles.Values.All(p => p.State == PuzzleState.Solved);
        }

        /// <summary>
        /// 特定グループの進行状況を取得
        /// </summary>
        public (int solved, int total) GetGroupProgress(int group)
        {
            if (!puzzleGroups.ContainsKey(group))
                return (0, 0);

            var puzzles = puzzleGroups[group];
            int solved = puzzles.Count(p => p.State == PuzzleState.Solved);
            return (solved, puzzles.Count);
        }

        /// <summary>
        /// 全体の進行状況を取得
        /// </summary>
        public (int solved, int total) GetTotalProgress()
        {
            int solved = allPuzzles.Values.Count(p => p.State == PuzzleState.Solved);
            return (solved, allPuzzles.Count);
        }

        /// <summary>
        /// 謎を取得
        /// </summary>
        public PuzzleBase GetPuzzle(string puzzleId)
        {
            return allPuzzles.TryGetValue(puzzleId, out var puzzle) ? puzzle : null;
        }

        /// <summary>
        /// 利用可能な謎のリストを取得
        /// </summary>
        public List<PuzzleBase> GetAvailablePuzzles()
        {
            return allPuzzles.Values.Where(p => p.State == PuzzleState.Available).ToList();
        }
    }
}
