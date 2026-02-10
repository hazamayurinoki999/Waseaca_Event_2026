using UnityEngine;
using EscapeGame.Core;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 河野先生 - ベテラン・規律
    /// 理系/ベテラン/男性/60歳
    /// 宿題アイテム提出でヒント解放
    /// </summary>
    public class KonoTeacher : NPCBase
    {
        [Header("河野先生固有設定")]
        [SerializeField] private string homeworkItemId = "item_homework";

        protected override void Start()
        {
            base.Start();
        }

        public override bool CanInteract()
        {
            return true;
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // 宿題アイテムを提出済みならヒント提供可能
            return flagManager?.GetFlag($"submitted_{homeworkItemId}") ?? false;
        }

        /// <summary>
        /// 宿題を提出
        /// </summary>
        public bool SubmitHomework()
        {
            if (flagManager?.GetFlag($"item_{homeworkItemId}") != true)
            {
                Debug.Log("[河野先生] 宿題を持っていないようだな。");
                return false;
            }

            flagManager.SetFlag($"submitted_{homeworkItemId}", true);
            flagManager.SetFlag($"item_{homeworkItemId}", false); // アイテム消費
            Debug.Log("[河野先生] よし、宿題を確認した。何か聞きたいことはあるか？");
            return true;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            // 謎の核心に近い情報
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Direction,
                hintText = GetKonoHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetKonoHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "ふむ…この問題には明確なルールがある。まずそれを見つけなさい。",
                2 => "規則性を見つけたか？次はその規則を適用する順序だ。",
                3 => "最初から順番に辿ってみろ。答えは必ずそこにある。",
                _ => "努力を怠るな。"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            bool hasHomework = flagManager?.GetFlag($"item_{homeworkItemId}") ?? false;
            bool hasSubmitted = flagManager?.GetFlag($"submitted_{homeworkItemId}") ?? false;

            if (hasSubmitted)
            {
                return GetAfterSubmitDialogue();
            }
            else if (hasHomework)
            {
                return GetWithHomeworkDialogue();
            }
            return GetDefaultDialogue();
        }

        private DialogueData GetDefaultDialogue()
        {
            return new DialogueData
            {
                dialogueId = "kono_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "何だ。宿題も持たずに話しかけてくるとは…",
                        expression = ExpressionType.Angry
                    },
                    new DialogueLine
                    {
                        text = "まず宿題を見つけて持ってきなさい。話はそれからだ。",
                        expression = ExpressionType.Normal
                    }
                }
            };
        }

        private DialogueData GetWithHomeworkDialogue()
        {
            return new DialogueData
            {
                dialogueId = "kono_with_homework",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "ほう、宿題を持っているな。見せてみろ。",
                        expression = ExpressionType.Normal
                    },
                    new DialogueLine
                    {
                        text = "",
                        choices = new System.Collections.Generic.List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "宿題を渡す",
                                setFlagId = "kono_submit_homework"
                            },
                            new DialogueChoice
                            {
                                choiceText = "まだ渡さない",
                                setFlagId = ""
                            }
                        }
                    }
                }
            };
        }

        private DialogueData GetAfterSubmitDialogue()
        {
            return new DialogueData
            {
                dialogueId = "kono_after_submit",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "宿題は確認した。困っていることがあれば聞いてやろう。",
                        expression = ExpressionType.Normal
                    }
                }
            };
        }
    }
}
