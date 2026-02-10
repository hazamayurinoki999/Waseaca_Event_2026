using UnityEngine;
using EscapeGame.Core;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 大野先生 - 英語・ダジャレ
    /// 文系/英語/女性/45歳
    /// 英語ダジャレクイズ正解で報酬
    /// </summary>
    public class OnoTeacher : NPCBase
    {
        [Header("大野先生固有設定")]
        [SerializeField] private string punQuizPuzzleId = "puzzle_english_pun";
        [SerializeField] private List<PunQuiz> punQuizzes = new List<PunQuiz>();

        private int currentQuizIndex = 0;
        private int correctAnswers = 0;

        [System.Serializable]
        public class PunQuiz
        {
            public string question;
            public string correctAnswer;
            public string punExplanation;
        }

        protected override void Start()
        {
            base.Start();
            InitializeDefaultQuizzes();
        }

        private void InitializeDefaultQuizzes()
        {
            if (punQuizzes.Count == 0)
            {
                punQuizzes.Add(new PunQuiz
                {
                    question = "What do you call a fish without eyes?",
                    correctAnswer = "fsh",
                    punExplanation = "「I」がないからFSH！目(eye)とI(アイ)をかけてるの！"
                });
                punQuizzes.Add(new PunQuiz
                {
                    question = "Why did the bicycle fall over?",
                    correctAnswer = "two-tired",
                    punExplanation = "疲れた(tired)と2つのタイヤ(two-tired)をかけてるの！"
                });
                punQuizzes.Add(new PunQuiz
                {
                    question = "What do you call a bear with no teeth?",
                    correctAnswer = "gummy bear",
                    punExplanation = "歯がないからグミベア！お菓子のグミベアとかけてるの！"
                });
            }
        }

        public override bool CanInteract()
        {
            return true;
        }

        public override bool CanProvideHint(string puzzleId)
        {
            return correctAnswers >= 1;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Perspective,
                hintText = GetOnoHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetOnoHintText(string puzzleId, int level)
        {
            return level switch
            {
                1 => "英語で考えてみて！言葉遊びがヒントになるかも！",
                2 => "発音してみて！何か聞こえてこない？",
                3 => "答えは二つの意味を持つ言葉よ！",
                _ => "ダジャレって奥が深いでしょ？あはは！"
            };
        }

        /// <summary>
        /// クイズに回答
        /// </summary>
        public bool AnswerQuiz(string answer)
        {
            if (currentQuizIndex >= punQuizzes.Count) return false;

            var quiz = punQuizzes[currentQuizIndex];
            bool isCorrect = answer.ToLower().Contains(quiz.correctAnswer.ToLower());

            if (isCorrect)
            {
                correctAnswers++;
                currentQuizIndex++;
                Debug.Log($"[大野先生] 正解！ {quiz.punExplanation}");
                
                if (correctAnswers >= punQuizzes.Count)
                {
                    flagManager?.SetFlag($"puzzle_completed_{punQuizPuzzleId}", true);
                }
                return true;
            }
            else
            {
                Debug.Log("[大野先生] 残念！もう一度考えてみて！");
                return false;
            }
        }

        protected override DialogueData GetCurrentDialogue()
        {
            bool allCompleted = correctAnswers >= punQuizzes.Count;

            if (allCompleted)
            {
                return GetCompletedDialogue();
            }
            return GetQuizDialogue();
        }

        private DialogueData GetQuizDialogue()
        {
            var quiz = currentQuizIndex < punQuizzes.Count ? punQuizzes[currentQuizIndex] : null;

            return new DialogueData
            {
                dialogueId = "ono_quiz",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "あら、英語のダジャレクイズに挑戦する？あはは！",
                        expression = ExpressionType.Happy
                    },
                    new DialogueLine
                    {
                        text = quiz != null ? $"問題！ {quiz.question}" : "問題が終わっちゃった！",
                        expression = ExpressionType.Excited
                    }
                }
            };
        }

        private DialogueData GetCompletedDialogue()
        {
            return new DialogueData
            {
                dialogueId = "ono_completed",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "やったね！全問正解！あなたはダジャレマスターよ！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "これからも英語を楽しんでね！あはは！",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
