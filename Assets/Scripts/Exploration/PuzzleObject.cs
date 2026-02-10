using UnityEngine;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// 謎解きが必要なオブジェクト
    /// 暗証番号入力パネル、パズル装置など
    /// </summary>
    public class PuzzleObject : InteractableObject
    {
        [Header("謎設定")]
        [SerializeField] private string puzzleId;
        [SerializeField] private Puzzle.PuzzleBase linkedPuzzle;

        [Header("解決後")]
        [SerializeField] private bool hideAfterSolved = false;
        [SerializeField] private Sprite solvedSprite;

        private bool isSolved = false;
        private SpriteRenderer spriteRenderer;

        protected override void Start()
        {
            base.Start();
            spriteRenderer = GetComponent<SpriteRenderer>();

            // パズル解決イベントを購読
            if (linkedPuzzle != null)
            {
                linkedPuzzle.OnPuzzleSolved += OnPuzzleSolved;
            }
        }

        private void OnDestroy()
        {
            if (linkedPuzzle != null)
            {
                linkedPuzzle.OnPuzzleSolved -= OnPuzzleSolved;
            }
        }

        public override void Examine()
        {
            if (isSolved)
            {
                UI.UIManager.Instance?.ShowMessage("すでに解決済みだ。");
                return;
            }

            Debug.Log($"[PuzzleObject] {displayName}の謎を表示");

            // パズルUIを開く
            if (linkedPuzzle != null)
            {
                var puzzleUI = FindFirstObjectByType<UI.PuzzleUI>();
                puzzleUI?.Show(linkedPuzzle);
            }
            else
            {
                // JSONベースのパズル
                var puzzleLoader = FindFirstObjectByType<Puzzle.PuzzleLoader>();
                var puzzleContent = puzzleLoader?.GetPuzzle(puzzleId);
                
                if (puzzleContent != null)
                {
                    UI.UIManager.Instance?.ShowPuzzleInput(puzzleId, puzzleContent.question);
                }
            }
        }

        private void OnPuzzleSolved(Puzzle.PuzzleBase puzzle)
        {
            isSolved = true;
            
            if (hideAfterSolved)
            {
                gameObject.SetActive(false);
            }
            else if (solvedSprite != null && spriteRenderer != null)
            {
                spriteRenderer.sprite = solvedSprite;
            }

            // 報酬を付与
            ApplyReward();
        }

        public override void RefreshState()
        {
            base.RefreshState();

            // 既に解決済みかチェック
            isSolved = flagManager?.GetFlag($"puzzle_completed_{puzzleId}") ?? false;
            
            if (isSolved && hideAfterSolved)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
