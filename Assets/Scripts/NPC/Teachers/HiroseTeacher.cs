using UnityEngine;
using EscapeGame.Core;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 廣瀬先生 - 新人・共感型
    /// 理系/新人/イケメン
    /// パーマを気にしている
    /// </summary>
    public class HiroseTeacher : NPCBase
    {
        [Header("廣瀬先生固有設定")]
        [SerializeField] private int favorabilityThreshold = 30; // ヒント解放に必要な好感度

        private bool worryingAboutHair = true;

        protected override void Start()
        {
            base.Start();
        }

        public override bool CanInteract()
        {
            return true; // 常に話しかけられる
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // 好感度が一定以上でヒント提供
            int favorability = flagManager?.GetFavorability(NPCId) ?? 0;
            return favorability >= favorabilityThreshold;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            // 初歩的な観察系ヒント
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Target,
                hintText = GetHiroseHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetHiroseHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "あっ、その問題ですか？僕も最初は難しいと思いました…",
                2 => "えっと、周りをよく観察してみるといいかもしれません！",
                3 => "あ、あそこに何かありませんでしたっけ？見てみてください！",
                _ => "一緒に頑張りましょう！"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            // 髪を気にしている会話パターン
            if (worryingAboutHair)
            {
                return GetHairWorryDialogue();
            }

            return GetNormalDialogue();
        }

        private DialogueData GetHairWorryDialogue()
        {
            return new DialogueData
            {
                dialogueId = "hirose_hair_worry",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "あ、あの…僕のパーマ、変じゃないですか…？",
                        expression = ExpressionType.Worried
                    },
                    new DialogueLine
                    {
                        text = "",
                        choices = new System.Collections.Generic.List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "似合ってますよ！",
                                favorabilityChange = 20,
                                setFlagId = "hirose_complimented"
                            },
                            new DialogueChoice
                            {
                                choiceText = "えっと…",
                                favorabilityChange = 0
                            },
                            new DialogueChoice
                            {
                                choiceText = "正直微妙かも…",
                                favorabilityChange = -10
                            }
                        }
                    },
                    new DialogueLine
                    {
                        text = "そ、そうですか…ありがとうございます！",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }

        private DialogueData GetNormalDialogue()
        {
            return new DialogueData
            {
                dialogueId = "hirose_normal",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "何かお手伝いできることありますか？",
                        expression = ExpressionType.Normal
                    }
                }
            };
        }
    }
}
