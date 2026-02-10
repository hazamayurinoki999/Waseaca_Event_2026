using UnityEngine;
using EscapeGame.Core;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 渡辺先生 - 数学・熱血
    /// 理系/数学/男性/30歳/元野球部
    /// 複数情報を集めて解く数学問題
    /// </summary>
    public class WatanabeTeacher : NPCBase
    {
        [Header("渡辺先生固有設定")]
        [SerializeField] private List<string> requiredInfoFlags = new List<string>
        {
            "info_math_clue_1",
            "info_math_clue_2",
            "info_math_clue_3"
        };
        [SerializeField] private string mathPuzzleId = "puzzle_math_challenge";

        protected override void Start()
        {
            base.Start();
        }

        public override bool CanInteract()
        {
            return true;
        }

        /// <summary>
        /// 数学パズルに挑戦可能か
        /// </summary>
        public bool CanChallengeMathPuzzle()
        {
            // 全ての情報を集めたか確認
            foreach (var flag in requiredInfoFlags)
            {
                if (!(flagManager?.GetFlag(flag) ?? false))
                {
                    return false;
                }
            }
            return true;
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // 数学パズルについてはヒント提供
            return puzzleId == mathPuzzleId && CanChallengeMathPuzzle();
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Target,
                hintText = GetWatanabeHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetWatanabeHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "数学ってのは、情報を整理することが大事なんだ！全部書き出してみろ！",
                2 => "数字の関係性を見つけろ！足し算か？掛け算か？それとも...！",
                3 => "よし、あとは計算だ！信じて答えを出せ！！",
                _ => "諦めるな！ファイトだ！！"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            bool canChallenge = CanChallengeMathPuzzle();
            bool puzzleCompleted = flagManager?.GetFlag($"puzzle_completed_{mathPuzzleId}") ?? false;

            if (puzzleCompleted)
            {
                return GetVictoryDialogue();
            }
            else if (canChallenge)
            {
                return GetChallengeDialogue();
            }
            return GetDefaultDialogue();
        }

        private DialogueData GetDefaultDialogue()
        {
            int collectedCount = 0;
            foreach (var flag in requiredInfoFlags)
            {
                if (flagManager?.GetFlag(flag) ?? false) collectedCount++;
            }

            return new DialogueData
            {
                dialogueId = "watanabe_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "おう！数学の問題に挑戦したいのか！？",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = $"でもまだ情報が足りないな！今のところ{collectedCount}/{requiredInfoFlags.Count}だ！",
                        expression = ExpressionType.Normal
                    },
                    new DialogueLine
                    {
                        text = "塾のあちこちにヒントがあるはずだ！探してこい！！",
                        expression = ExpressionType.Excited
                    }
                }
            };
        }

        private DialogueData GetChallengeDialogue()
        {
            return new DialogueData
            {
                dialogueId = "watanabe_challenge",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "よっしゃあ！！全部集めたな！！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "いよいよ本番だ！この数学問題を解いてみろ！！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "",
                        choices = new System.Collections.Generic.List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "挑戦する！",
                                setFlagId = "watanabe_challenge_started"
                            },
                            new DialogueChoice
                            {
                                choiceText = "もう少し考える...",
                                setFlagId = ""
                            }
                        }
                    }
                }
            };
        }

        private DialogueData GetVictoryDialogue()
        {
            return new DialogueData
            {
                dialogueId = "watanabe_victory",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "やったな！！見事だ！！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "お前は最高だ！！その調子で最後まで頑張れ！！！",
                        expression = ExpressionType.Excited
                    }
                }
            };
        }
    }
}
