using UnityEngine;
using EscapeGame.Core;
using EscapeGame.Puzzle;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// シャーメイン先生 - アイテム知識
    /// 文系/女性/25歳/外国人教師
    /// アイテムの用途説明、使用可能場所の提示
    /// </summary>
    public class CharmaineTeacher : NPCBase
    {
        [Header("シャーメイン先生固有設定")]
        [SerializeField] private ItemSystem itemSystem;

        // アイテム説明データ
        private Dictionary<string, ItemExplanation> itemExplanations;

        [System.Serializable]
        public class ItemExplanation
        {
            public string description;
            public string usageHint;
            public List<string> usableLocations;
        }

        protected override void Start()
        {
            base.Start();
            itemSystem = FindFirstObjectByType<ItemSystem>();
            InitializeItemExplanations();
        }

        private void InitializeItemExplanations()
        {
            itemExplanations = new Dictionary<string, ItemExplanation>
            {
                {
                    "item_homework", new ItemExplanation
                    {
                        description = "This is homework! You should show it to a strict teacher.",
                        usageHint = "河野先生に見せると良いかもしれませんね。",
                        usableLocations = new List<string> { "職員室" }
                    }
                },
                {
                    "item_time_slow", new ItemExplanation
                    {
                        description = "A mysterious clock that can slow down time!",
                        usageHint = "早口の人と話すときに使ってみてください。",
                        usableLocations = new List<string> { "校長室" }
                    }
                },
                {
                    "item_disney_pin", new ItemExplanation
                    {
                        description = "A cute Disney pin! Someone might love this.",
                        usageHint = "ディズニーが好きな先生がいるかも？",
                        usableLocations = new List<string> { "廊下" }
                    }
                },
                {
                    "item_key_library", new ItemExplanation
                    {
                        description = "A key with a book symbol on it.",
                        usageHint = "図書室のどこかに使えそうです。",
                        usableLocations = new List<string> { "図書室" }
                    }
                }
            };
        }

        public override bool CanInteract()
        {
            return true;
        }

        /// <summary>
        /// アイテムの説明を取得
        /// </summary>
        public string GetItemExplanation(string itemId)
        {
            if (itemExplanations.TryGetValue(itemId, out var explanation))
            {
                return $"{explanation.description}\n\n{explanation.usageHint}";
            }
            return "Hmm, I'm not sure what this is for. Let me think...";
        }

        /// <summary>
        /// アイテムの使用可能場所を取得
        /// </summary>
        public List<string> GetItemUsableLocations(string itemId)
        {
            if (itemExplanations.TryGetValue(itemId, out var explanation))
            {
                return explanation.usableLocations;
            }
            return new List<string>();
        }

        public override bool CanProvideHint(string puzzleId)
        {
            return true; // アイテム関連のヒントは常に提供
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Target,
                hintText = GetCharmaineHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetCharmaineHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "Do you have any items? I can explain how to use them!",
                2 => "Every item has a special place where it works. Look carefully!",
                3 => "Try using your items on things that look suspicious!",
                _ => "Items are very important in this game. Collect them all!"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            // プレイヤーが持っているアイテムをチェック
            var items = itemSystem?.GetAllItems();
            bool hasItems = items != null && items.Count > 0;

            if (hasItems)
            {
                return GetItemExplanationDialogue(items[0].itemId);
            }
            return GetDefaultDialogue();
        }

        private DialogueData GetDefaultDialogue()
        {
            return new DialogueData
            {
                dialogueId = "charmaine_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "Hello! I'm Charmaine. Nice to meet you!",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = "If you find any items, show them to me! I know a lot about them.",
                        expression = ExpressionType.Normal
                    },
                    new DialogueLine
                    {
                        text = "アイテムを見つけたら、私に見せてね！使い方を教えてあげるわ！",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }

        private DialogueData GetItemExplanationDialogue(string itemId)
        {
            string explanation = GetItemExplanation(itemId);

            return new DialogueData
            {
                dialogueId = "charmaine_item_explain",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "Oh! You have an item! Let me see...",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = explanation,
                        expression = ExpressionType.Thinking
                    },
                    new DialogueLine
                    {
                        text = "Good luck! がんばってね！",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
