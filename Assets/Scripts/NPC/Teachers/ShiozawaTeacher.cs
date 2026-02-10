using UnityEngine;
using EscapeGame.Core;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 塩澤先生 - 校長・時間ギミック
    /// 理系/校長/非常に早口
    /// 「時間を遅くするアイテム」使用時のみ正常会話可能
    /// </summary>
    public class ShiozawaTeacher : NPCBase
    {
        [Header("塩澤先生固有設定")]
        [SerializeField] private string timeSlowItemFlag = "item_time_slow_active";
        [SerializeField] private float superFastSpeed = 0.005f; // 超早口

        private bool isTimeSlowed = false;

        protected override void Start()
        {
            base.Start();
            
            // フラグ変更を監視
            if (flagManager != null)
            {
                flagManager.OnFlagChanged += OnFlagChanged;
            }
        }

        private void OnDestroy()
        {
            if (flagManager != null)
            {
                flagManager.OnFlagChanged -= OnFlagChanged;
            }
        }

        private void OnFlagChanged(string flagId, bool value)
        {
            if (flagId == timeSlowItemFlag)
            {
                isTimeSlowed = value;
                Debug.Log(isTimeSlowed 
                    ? "[塩澤先生] 時間がゆっくりになりました。今なら話が聞けます。" 
                    : "[塩澤先生] 時間が元に戻りました。");
            }
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // 時間遅延アイテム使用中のみヒント提供可能
            return isTimeSlowed;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            if (!isTimeSlowed)
            {
                // 読めないヒント（演出用）
                return new HintData
                {
                    puzzleId = puzzleId,
                    hintLevel = 0,
                    type = HintType.Perspective,
                    hintText = "（早すぎて読み取れない…！）",
                    speakerNpcId = NPCId
                };
            }

            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Direction,
                hintText = GetShiozawaHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetShiozawaHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "ふむ、時間というものは不思議なものでしてな…",
                2 => "この塾には、時を操る秘密があるのじゃよ。",
                3 => "校長室の時計を見てみなさい。何か気づくことがあるかもしれん。",
                _ => "時は金なり、じゃぞ。"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            if (!isTimeSlowed)
            {
                return GetFastDialogue();
            }
            return GetNormalDialogue();
        }

        /// <summary>
        /// 早口会話（読めない）
        /// </summary>
        private DialogueData GetFastDialogue()
        {
            return new DialogueData
            {
                dialogueId = "shiozawa_fast",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "やあ君その問題についてはだな実はこの塾にはある秘密があってそれを解くには時間について考える必要があるのだがそもそも時間とは何かというと古代ギリシャの哲学者たちは...",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "（早すぎて何を言っているか分からない…！）",
                        expression = ExpressionType.Normal
                    }
                }
            };
        }

        /// <summary>
        /// 通常速度会話（アイテム使用時）
        /// </summary>
        private DialogueData GetNormalDialogue()
        {
            return new DialogueData
            {
                dialogueId = "shiozawa_normal",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "おお、時間がゆっくり流れておるな。",
                        expression = ExpressionType.Surprised
                    },
                    new DialogueLine
                    {
                        text = "こうして話せるのも久しぶりじゃ。何か聞きたいことはあるかね？",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
