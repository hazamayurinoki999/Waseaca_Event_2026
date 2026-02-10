using UnityEngine;
using EscapeGame.Core;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 栗原先生 - ディズニー好き
    /// 文系/女性/25歳
    /// ディズニー関連アイテム提供で裏設定/探索補助
    /// </summary>
    public class KuriharaTeacher : NPCBase
    {
        [Header("栗原先生固有設定")]
        [SerializeField] private List<string> disneyItemIds = new List<string>
        {
            "item_disney_pin",
            "item_disney_ticket",
            "item_disney_plush"
        };
        [SerializeField] private List<string> secretInfoFlags = new List<string>();

        private int disneyItemsGiven = 0;

        protected override void Start()
        {
            base.Start();
        }

        public override bool CanInteract()
        {
            return true;
        }

        /// <summary>
        /// ディズニーアイテムを渡す
        /// </summary>
        public bool GiveDisneyItem(string itemId)
        {
            if (!disneyItemIds.Contains(itemId))
            {
                Debug.Log("[栗原先生] うーん、これはディズニーグッズじゃないなぁ...");
                return false;
            }

            if (!(flagManager?.GetFlag($"item_{itemId}") ?? false))
            {
                Debug.Log("[栗原先生] そのアイテムは持ってないみたいだね！");
                return false;
            }

            // アイテムを消費
            flagManager.SetFlag($"item_{itemId}", false);
            disneyItemsGiven++;

            // 裏設定を解放
            if (disneyItemsGiven <= secretInfoFlags.Count && secretInfoFlags.Count > 0)
            {
                flagManager?.SetFlag(secretInfoFlags[disneyItemsGiven - 1], true);
            }

            Debug.Log($"[栗原先生] わあ！ありがとう！これ大好き！お礼に秘密を教えるね！");
            return true;
        }

        public override bool CanProvideHint(string puzzleId)
        {
            return disneyItemsGiven >= 1;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Target,
                hintText = GetKuriharaHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetKuriharaHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "ねえねえ、この塾にはね、隠された場所があるの！探してみて！",
                2 => "壁をよーく見てみて！何か変なところない？",
                3 => "シンデレラ城みたいに、秘密の入り口があるかも！",
                _ => "夢を信じれば、きっと見つかるよ！"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            bool hasDisneyItem = false;
            foreach (var itemId in disneyItemIds)
            {
                if (flagManager?.GetFlag($"item_{itemId}") ?? false)
                {
                    hasDisneyItem = true;
                    break;
                }
            }

            if (disneyItemsGiven > 0)
            {
                return GetHappyDialogue();
            }
            else if (hasDisneyItem)
            {
                return GetExcitedDialogue();
            }
            return GetDefaultDialogue();
        }

        private DialogueData GetDefaultDialogue()
        {
            return new DialogueData
            {
                dialogueId = "kurihara_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "こんにちは！ディズニーは好き？私は大好き！",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = "もしディズニーのグッズを見つけたら、見せてくれると嬉しいな♪",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "お礼に、この塾の秘密を教えてあげるね！",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }

        private DialogueData GetExcitedDialogue()
        {
            return new DialogueData
            {
                dialogueId = "kurihara_excited",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "わあ！それってディズニーグッズ！？見せて見せて！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "",
                        choices = new System.Collections.Generic.List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "プレゼントする",
                                setFlagId = "kurihara_give_item"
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

        private DialogueData GetHappyDialogue()
        {
            return new DialogueData
            {
                dialogueId = "kurihara_happy",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "ありがとう！大事にするね！",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = "約束通り、秘密を教えるね。この塾にはね、隠し通路があるの！",
                        expression = ExpressionType.Excited
                    }
                }
            };
        }
    }
}
