using UnityEngine;
using EscapeGame.Core;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 大神先生 - 受付・多忙
    /// 文系/女性/30歳/常に忙しい
    /// 雑務を手伝うと報酬
    /// </summary>
    public class OgamiTeacher : NPCBase
    {
        [Header("大神先生固有設定")]
        [SerializeField] private List<string> taskFlags = new List<string>
        {
            "task_deliver_documents",
            "task_organize_shelf",
            "task_find_key"
        };
        [SerializeField] private string rewardItemId = "item_reception_code";

        private int completedTasks = 0;

        protected override void Start()
        {
            base.Start();
            
            // タスク完了を監視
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
            if (value && taskFlags.Contains(flagId))
            {
                completedTasks++;
                CheckReward();
            }
        }

        private void CheckReward()
        {
            if (completedTasks >= taskFlags.Count)
            {
                flagManager?.SetFlag(rewardItemId, true);
                Debug.Log("[大神先生] ありがとう！これは感謝のしるしよ！");
            }
        }

        public override bool CanInteract()
        {
            return true;
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // タスクを1つ以上完了でヒント
            return completedTasks >= 1;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Target,
                hintText = GetOgamiHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetOgamiHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "あ、それね！受付にはいろんな情報が集まるの。",
                2 => "書類の中に何かあったかも…ちょっと待ってね！",
                3 => "これこれ！この番号、どこかで使えるんじゃない？",
                _ => "ごめんね、今ちょっと忙しくて…！"
            };
        }

        /// <summary>
        /// 完了したタスク数を取得
        /// </summary>
        public int GetCompletedTaskCount()
        {
            return completedTasks;
        }

        /// <summary>
        /// 残りタスクを取得
        /// </summary>
        public List<string> GetRemainingTasks()
        {
            var remaining = new List<string>();
            foreach (var task in taskFlags)
            {
                if (!(flagManager?.GetFlag(task) ?? false))
                {
                    remaining.Add(task);
                }
            }
            return remaining;
        }

        protected override DialogueData GetCurrentDialogue()
        {
            bool hasReward = flagManager?.GetFlag(rewardItemId) ?? false;

            if (hasReward)
            {
                return GetRewardedDialogue();
            }
            else if (completedTasks > 0)
            {
                return GetProgressDialogue();
            }
            return GetDefaultDialogue();
        }

        private DialogueData GetDefaultDialogue()
        {
            return new DialogueData
            {
                dialogueId = "ogami_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "あ、ちょっと待って！今手が離せなくて…！",
                        expression = ExpressionType.Worried
                    },
                    new DialogueLine
                    {
                        text = "書類を届けたり、棚を整理したり、鍵を探したり…やることが山積みなの！",
                        expression = ExpressionType.Worried
                    },
                    new DialogueLine
                    {
                        text = "",
                        choices = new System.Collections.Generic.List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "手伝いましょうか？",
                                setFlagId = "ogami_help_offered",
                                favorabilityChange = 10
                            },
                            new DialogueChoice
                            {
                                choiceText = "大変ですね...",
                                setFlagId = ""
                            }
                        }
                    }
                }
            };
        }

        private DialogueData GetProgressDialogue()
        {
            int remaining = taskFlags.Count - completedTasks;
            return new DialogueData
            {
                dialogueId = "ogami_progress",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = $"ありがとう！あと{remaining}つお願いできる？",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }

        private DialogueData GetRewardedDialogue()
        {
            return new DialogueData
            {
                dialogueId = "ogami_rewarded",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "本当に助かった！ありがとう！",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = "もう何かあったらいつでも聞いてね！",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
