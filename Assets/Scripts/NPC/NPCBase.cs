using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.NPC
{
    /// <summary>
    /// 教師NPCの基底クラス
    /// 全12名の教師はこのクラスを継承して実装
    /// </summary>
    public abstract class NPCBase : MonoBehaviour
    {
        [Header("基本情報")]
        [SerializeField] protected NPCData npcData;
        
        [Header("ビジュアル")]
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] protected List<Sprite> expressionSprites; // 表情差分
        
        public string NPCId => npcData?.npcId ?? "";
        public string DisplayName => npcData?.displayName ?? "";
        public NPCAttribute Attribute => npcData?.attribute ?? NPCAttribute.None;
        
        protected Core.FlagManager flagManager;
        protected Core.TimerSystem timerSystem;
        protected DialogueSystem dialogueSystem;

        protected virtual void Start()
        {
            flagManager = Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>();
            timerSystem = Core.GameManager.Instance?.GetComponentInChildren<Core.TimerSystem>();
            dialogueSystem = FindFirstObjectByType<DialogueSystem>();
        }

        /// <summary>
        /// プレイヤーとのインタラクション
        /// </summary>
        public virtual void Interact()
        {
            if (!CanInteract())
            {
                ShowLockedMessage();
                return;
            }

            var dialogue = GetCurrentDialogue();
            if (dialogue != null)
            {
                dialogueSystem?.StartDialogue(this, dialogue);
            }
        }

        /// <summary>
        /// インタラクション可能かどうか
        /// </summary>
        public virtual bool CanInteract()
        {
            return true; // デフォルトは常に可能
        }

        /// <summary>
        /// ヒント提供可能かどうか
        /// </summary>
        public abstract bool CanProvideHint(string puzzleId);

        /// <summary>
        /// ヒントを取得
        /// </summary>
        public abstract HintData GetHint(string puzzleId, int hintLevel);

        /// <summary>
        /// 現在の会話内容を取得
        /// </summary>
        protected abstract DialogueData GetCurrentDialogue();

        /// <summary>
        /// ロック時のメッセージ表示
        /// </summary>
        protected virtual void ShowLockedMessage()
        {
            Debug.Log($"[NPC] {DisplayName}は今話せません");
        }

        /// <summary>
        /// 表情を変更
        /// </summary>
        public void SetExpression(ExpressionType expression)
        {
            int index = (int)expression;
            if (index < expressionSprites.Count && spriteRenderer != null)
            {
                spriteRenderer.sprite = expressionSprites[index];
            }
        }
    }

    public enum NPCAttribute
    {
        None,
        Science,    // 理系
        Literature  // 文系
    }

    public enum ExpressionType
    {
        Normal,     // 通常
        Happy,      // 嬉しい
        Sad,        // 悲しい
        Angry,      // 怒り
        Surprised,  // 驚き
        Thinking,   // 考え中
        Worried,    // 心配
        Excited     // 興奮
    }
}
