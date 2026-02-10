using UnityEngine;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// 引き出し・ロッカー・棚などの収納オブジェクト
    /// </summary>
    public class ContainerObject : InteractableObject
    {
        [Header("収納設定")]
        [SerializeField] private bool isOpen = false;
        [SerializeField] private bool requiresKey = false;
        [SerializeField] private string keyItemId;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Sprite closedSprite;

        [Header("中身")]
        [SerializeField] private string containedItemId;
        [SerializeField] private string containedItemName;
        [SerializeField] private bool itemTaken = false;

        private SpriteRenderer spriteRenderer;

        protected override void Start()
        {
            base.Start();
            spriteRenderer = GetComponent<SpriteRenderer>();
            UpdateSprite();
        }

        public override void Examine()
        {
            if (!isOpen)
            {
                TryOpen();
            }
            else
            {
                ExamineContents();
            }
        }

        private void TryOpen()
        {
            if (requiresKey)
            {
                var itemSystem = FindFirstObjectByType<Puzzle.ItemSystem>();
                if (itemSystem == null || !itemSystem.HasItem(keyItemId))
                {
                    UI.UIManager.Instance?.ShowMessage($"{displayName}には鍵がかかっている...");
                    return;
                }

                // 鍵を使う
                itemSystem.UseItem(keyItemId);
                UI.UIManager.Instance?.ShowMessage($"鍵を使って{displayName}を開けた！");
            }

            isOpen = true;
            UpdateSprite();
            flagManager?.SetFlag($"opened_{objectId}", true);
            
            ExamineContents();
        }

        private void ExamineContents()
        {
            if (itemTaken || string.IsNullOrEmpty(containedItemId))
            {
                UI.UIManager.Instance?.ShowMessage($"{displayName}の中は空だ...");
                return;
            }

            // アイテムを取得
            var itemSystem = FindFirstObjectByType<Puzzle.ItemSystem>();
            itemSystem?.AddItem(containedItemId);
            itemTaken = true;
            flagManager?.SetFlag($"taken_{containedItemId}", true);
            
            UI.UIManager.Instance?.ShowMessage($"{containedItemName}を手に入れた！");
        }

        private void UpdateSprite()
        {
            if (spriteRenderer == null) return;
            spriteRenderer.sprite = isOpen ? openSprite : closedSprite;
        }

        protected override void OnItemUsed(string itemId)
        {
            if (itemId == keyItemId && requiresKey && !isOpen)
            {
                isOpen = true;
                UpdateSprite();
                flagManager?.SetFlag($"opened_{objectId}", true);
                UI.UIManager.Instance?.ShowMessage($"{displayName}を開けた！");
            }
        }
    }
}
