using UnityEngine;
using EscapeGame.Core;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 佐藤先生 - 文系・ルート記憶
    /// 文系/男性/45歳/受験指導が得意
    /// 正しい道・選択を覚える系の謎
    /// </summary>
    public class SatoTeacher : NPCBase
    {
        [Header("佐藤先生固有設定")]
        [SerializeField] private string memoryPuzzleId = "puzzle_memory_route";
        [SerializeField] private List<string> correctSequence = new List<string>();

        private List<string> playerSequence = new List<string>();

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
            return puzzleId == memoryPuzzleId;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Perspective,
                hintText = GetSatoHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetSatoHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "記憶力の問題だね。最初から順番に覚えていこう。",
                2 => "途中で間違えたら、最初からやり直すのが近道だよ。",
                3 => "落ち着いて。一つずつ確認しながら進めばいい。",
                _ => "焦らなくていいよ。じっくり考えよう。"
            };
        }

        /// <summary>
        /// プレイヤーの選択を記録
        /// </summary>
        public void RecordChoice(string choice)
        {
            playerSequence.Add(choice);
            Debug.Log($"[佐藤先生] 選択記録: {string.Join(" → ", playerSequence)}");
        }

        /// <summary>
        /// 現在の選択順序が正しいかチェック
        /// </summary>
        public bool CheckCurrentSequence()
        {
            if (playerSequence.Count > correctSequence.Count)
            {
                return false;
            }

            for (int i = 0; i < playerSequence.Count; i++)
            {
                if (playerSequence[i] != correctSequence[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// パズル完了チェック
        /// </summary>
        public bool IsPuzzleComplete()
        {
            if (playerSequence.Count != correctSequence.Count) return false;

            for (int i = 0; i < correctSequence.Count; i++)
            {
                if (playerSequence[i] != correctSequence[i]) return false;
            }

            return true;
        }

        /// <summary>
        /// 選択をリセット
        /// </summary>
        public void ResetSequence()
        {
            playerSequence.Clear();
            Debug.Log("[佐藤先生] 選択をリセットしました");
        }

        protected override DialogueData GetCurrentDialogue()
        {
            bool puzzleCompleted = flagManager?.GetFlag($"puzzle_completed_{memoryPuzzleId}") ?? false;

            if (puzzleCompleted)
            {
                return GetCompletedDialogue();
            }
            return GetDefaultDialogue();
        }

        private DialogueData GetDefaultDialogue()
        {
            return new DialogueData
            {
                dialogueId = "sato_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "やあ、記憶力のトレーニングに興味があるかい？",
                        expression = ExpressionType.Normal
                    },
                    new DialogueLine
                    {
                        text = "受験では、正しい順序を覚えることがとても大切なんだ。",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = "この塾のどこかに、順番がヒントになっている場所があるよ。",
                        expression = ExpressionType.Thinking
                    }
                }
            };
        }

        private DialogueData GetCompletedDialogue()
        {
            return new DialogueData
            {
                dialogueId = "sato_completed",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "素晴らしい！完璧な順序だったね。",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = "君の記憶力は本物だ。これからも頑張ってね。",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
