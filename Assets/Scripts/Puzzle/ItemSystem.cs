using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Puzzle
{
    /// <summary>
    /// アイテム管理システム
    /// </summary>
    public class ItemSystem : MonoBehaviour
    {
        private Dictionary<string, ItemData> inventory = new Dictionary<string, ItemData>();
        
        [SerializeField] private List<ItemDataSO> itemDatabase = new List<ItemDataSO>();

        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData> OnItemUsed;
        public event Action<ItemData> OnItemRemoved;

        /// <summary>
        /// アイテムを追加
        /// </summary>
        public void AddItem(ItemData item)
        {
            if (item == null || string.IsNullOrEmpty(item.itemId)) return;

            if (inventory.ContainsKey(item.itemId))
            {
                // スタック可能なら個数を増やす
                if (item.isStackable)
                {
                    inventory[item.itemId].quantity += item.quantity;
                }
                return;
            }

            inventory[item.itemId] = item;
            Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>()?.SetFlag($"item_{item.itemId}", true);
            
            OnItemAdded?.Invoke(item);
            Debug.Log($"[Item] {item.displayName}を入手しました");
        }

        public void AddItem(string itemId)
        {
            var itemSO = itemDatabase.Find(x => x.data.itemId == itemId);
            if (itemSO != null)
            {
                AddItem(itemSO.data);
            }
            else
            {
                Debug.LogWarning($"[Item] ID: {itemId} がデータベースに見つかりませんでした。");
                // フォールバック: 空のデータを作成して追加（エラー回避のため）
                // ただし、これだと名前などが空になるので、理想的にはデータベースを整備すべき
                // AddItem(new ItemData { itemId = itemId, displayName = itemId });
            }
        }

        /// <summary>
        /// アイテムを使用
        /// </summary>
        public bool UseItem(string itemId, string targetId = null)
        {
            if (!inventory.TryGetValue(itemId, out var item))
            {
                Debug.Log($"[Item] {itemId}を所持していません");
                return false;
            }

            // 使用可能な場所かチェック
            if (item.usableTargets.Count > 0 && !string.IsNullOrEmpty(targetId))
            {
                if (!item.usableTargets.Contains(targetId))
                {
                    Debug.Log($"[Item] {item.displayName}はここでは使えません");
                    return false;
                }
            }

            // 使用効果を適用
            ApplyItemEffect(item);
            
            // 消耗品なら個数を減らす
            if (item.isConsumable)
            {
                item.quantity--;
                if (item.quantity <= 0)
                {
                    RemoveItem(itemId);
                }
            }

            OnItemUsed?.Invoke(item);
            return true;
        }

        private void ApplyItemEffect(ItemData item)
        {
            var flagManager = Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>();
            
            switch (item.effect)
            {
                case ItemEffect.SetFlag:
                    flagManager?.SetFlag(item.effectTargetId, true);
                    break;
                case ItemEffect.SlowTime:
                    flagManager?.SetFlag("item_time_slow_active", true);
                    Debug.Log("[Item] 時間がゆっくりになった...");
                    break;
                case ItemEffect.Unlock:
                    flagManager?.SetFlag($"unlock_{item.effectTargetId}", true);
                    break;
            }
        }

        /// <summary>
        /// アイテムを削除
        /// </summary>
        public void RemoveItem(string itemId)
        {
            if (!inventory.TryGetValue(itemId, out var item)) return;

            inventory.Remove(itemId);
            Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>()?.SetFlag($"item_{itemId}", false);
            
            OnItemRemoved?.Invoke(item);
        }

        /// <summary>
        /// アイテムを所持しているか
        /// </summary>
        public bool HasItem(string itemId)
        {
            return inventory.ContainsKey(itemId);
        }

        /// <summary>
        /// アイテムを取得
        /// </summary>
        public ItemData GetItem(string itemId)
        {
            return inventory.TryGetValue(itemId, out var item) ? item : null;
        }

        /// <summary>
        /// 全アイテムを取得
        /// </summary>
        public List<ItemData> GetAllItems()
        {
            return new List<ItemData>(inventory.Values);
        }

        /// <summary>
        /// インベントリをクリア
        /// </summary>
        public void ClearInventory()
        {
            inventory.Clear();
        }
    }

    /// <summary>
    /// アイテムデータ
    /// </summary>
    [Serializable]
    public class ItemData
    {
        public string itemId;
        public string displayName;
        
        [TextArea(2, 4)]
        public string description;
        
        public Sprite icon;
        
        public bool isUsable = true;
        public bool isConsumable = false;
        public bool isStackable = false;
        public int quantity = 1;
        
        public ItemEffect effect;
        public string effectTargetId;
        
        public List<string> usableTargets = new List<string>(); // 使用可能な対象
    }

    /// <summary>
    /// アイテムデータ（ScriptableObject版）
    /// </summary>
    [CreateAssetMenu(fileName = "NewItemData", menuName = "EscapeGame/Item Data")]
    public class ItemDataSO : ScriptableObject
    {
        public ItemData data;
    }

    public enum ItemEffect
    {
        None,
        SetFlag,
        SlowTime,
        Unlock,
        Combine
    }
}
