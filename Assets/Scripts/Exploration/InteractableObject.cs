using System;
using UnityEngine;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// 調べられるオブジェクト基底クラス
    /// 部屋の中のクリック可能なオブジェクト
    /// </summary>
    public class InteractableObject : MonoBehaviour
    {
        [Header("基本情報")]
        [SerializeField] protected string objectId;
        [SerializeField] protected string displayName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite objectSprite;

        [Header("状態")]
        [SerializeField] protected bool isExamined = false;
        [SerializeField] protected bool isInteractable = true;
        [SerializeField] protected string requiredFlagToShow;
        [SerializeField] protected string requiredItemToUse;

        [Header("報酬")]
        [SerializeField] protected InteractionReward reward;

        public string ObjectId => objectId;
        public string DisplayName => displayName;
        public bool IsExamined => isExamined;
        public bool IsInteractable => isInteractable;

        public event Action<InteractableObject> OnExamined;

        protected Core.FlagManager flagManager;

        protected virtual void Start()
        {
            flagManager = FindFirstObjectByType<Core.FlagManager>();
            RefreshState();
        }

        /// <summary>
        /// 状態を更新
        /// </summary>
        public virtual void RefreshState()
        {
            if (!string.IsNullOrEmpty(requiredFlagToShow))
            {
                bool hasFlag = flagManager != null && flagManager.GetFlag(requiredFlagToShow);
                gameObject.SetActive(hasFlag);
            }
        }

        /// <summary>
        /// マウスクリック時の処理
        /// </summary>
        private void OnMouseDown()
        {
            if (!isInteractable) return;
            Examine();
        }

        /// <summary>
        /// オブジェクトを調べる
        /// </summary>
        public virtual void Examine()
        {
            Debug.Log("[Interactable] " + displayName + "を調べた");

            var uiManager = FindFirstObjectByType<UI.UIManager>();
            if (uiManager != null)
            {
                uiManager.ShowExaminationPanel(this);
            }

            if (!isExamined)
            {
                isExamined = true;
                if (flagManager != null)
                {
                    flagManager.SetFlag("examined_" + objectId, true);
                }
                
                if (reward != null)
                {
                    ApplyReward();
                }

                if (OnExamined != null)
                {
                    OnExamined.Invoke(this);
                }
            }
        }

        /// <summary>
        /// アイテムを使用する
        /// </summary>
        public virtual bool UseItem(string itemId)
        {
            if (string.IsNullOrEmpty(requiredItemToUse))
            {
                Debug.Log("[Interactable] " + displayName + "にはアイテムを使えません");
                return false;
            }

            if (itemId != requiredItemToUse)
            {
                Debug.Log("[Interactable] このアイテムは" + displayName + "には使えません");
                return false;
            }

            OnItemUsed(itemId);
            return true;
        }

        protected virtual void OnItemUsed(string itemId)
        {
            Debug.Log("[Interactable] " + displayName + "に" + itemId + "を使用しました");
            if (flagManager != null)
            {
                flagManager.SetFlag("used_" + itemId + "_on_" + objectId, true);
            }
        }

        protected virtual void ApplyReward()
        {
            if (reward == null) return;

            var uiManager = FindFirstObjectByType<UI.UIManager>();

            switch (reward.type)
            {
                case RewardType.Item:
                    var itemSystem = FindFirstObjectByType<Puzzle.ItemSystem>();
                    if (itemSystem != null)
                    {
                        itemSystem.AddItem(reward.targetId);
                    }
                    if (uiManager != null)
                    {
                        uiManager.ShowMessage(reward.displayName + "を手に入れた！");
                    }
                    break;

                case RewardType.Flag:
                    if (flagManager != null)
                    {
                        flagManager.SetFlag(reward.targetId, true);
                    }
                    break;

                case RewardType.Hint:
                    if (uiManager != null)
                    {
                        uiManager.ShowMessage(reward.hintText);
                    }
                    break;

                case RewardType.UnlockRoom:
                    if (RoomManager.Instance != null)
                    {
                        RoomManager.Instance.UnlockRoom(reward.targetId);
                    }
                    if (uiManager != null)
                    {
                        uiManager.ShowMessage(reward.displayName + "が開いた！");
                    }
                    break;
            }
        }

        public string GetDescription()
        {
            return description;
        }
    }

    [System.Serializable]
    public class InteractionReward
    {
        public RewardType type;
        public string targetId;
        public string displayName;
        public string hintText;
    }

    public enum RewardType
    {
        None,
        Item,
        Flag,
        Hint,
        UnlockRoom
    }
}
