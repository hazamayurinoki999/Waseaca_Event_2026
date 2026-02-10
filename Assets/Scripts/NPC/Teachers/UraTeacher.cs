using UnityEngine;
using EscapeGame.Core;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 浦先生 - 最終救済
    /// 理系/超元気
    /// 残り5分以下で出現、1回限り
    /// </summary>
    public class UraTeacher : NPCBase
    {
        [Header("浦先生固有設定")]
        [SerializeField] private float criticalTimeThreshold = 5f * 60f; // 残り5分
        
        private bool hasAppeared = false;
        private bool hasGivenFinalHint = false;

        protected override void Start()
        {
            base.Start();
            
            // ゲームオブジェクトを非表示に（条件達成まで）
            gameObject.SetActive(false);
            
            // タイマーイベント購読
            if (timerSystem != null)
            {
                timerSystem.OnTimeCritical5Min += OnCriticalTime;
            }
        }

        private void OnDestroy()
        {
            if (timerSystem != null)
            {
                timerSystem.OnTimeCritical5Min -= OnCriticalTime;
            }
        }

        private void OnCriticalTime()
        {
            if (!hasAppeared)
            {
                Appear();
            }
        }

        /// <summary>
        /// 浦先生出現
        /// </summary>
        private void Appear()
        {
            hasAppeared = true;
            gameObject.SetActive(true);
            
            Debug.Log("[浦先生] 大丈夫!? まだ間に合うよ!! 絶対クリアできる!!");
            
            // 出現アニメーション等をトリガー
            SetExpression(ExpressionType.Excited);
        }

        public override bool CanInteract()
        {
            return hasAppeared && !hasGivenFinalHint;
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // 一回限りのヒント
            return hasAppeared && !hasGivenFinalHint;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            if (hasGivenFinalHint)
            {
                return null;
            }

            hasGivenFinalHint = true;

            // 最終救済ヒント（クリア保証用、ただし答えは直接言わない）
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = 3,
                type = HintType.Direction,
                hintText = GetFinalHintText(puzzleId),
                speakerNpcId = NPCId
            };
        }

        private string GetFinalHintText(string puzzleId)
        {
            // 最も導きやすいヒント（ただし答えではない）
            return "よし！最後のヒントだ！\n\n" +
                   "今まで集めた情報を全部使うんだ！\n" +
                   "特に【重要なキーワード】に注目して！\n" +
                   "順番が大事だぞ！最初から見直してみて！\n\n" +
                   "君なら絶対できる！！信じてる！！";
        }

        protected override DialogueData GetCurrentDialogue()
        {
            if (hasGivenFinalHint)
            {
                return GetAfterHintDialogue();
            }
            return GetAppearanceDialogue();
        }

        private DialogueData GetAppearanceDialogue()
        {
            return new DialogueData
            {
                dialogueId = "ura_appearance",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "おーい！！大丈夫か！？",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "時間がないのは分かってる！でも焦らないで！！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "俺が最後のヒントを出すから、絶対諦めるなよ！！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "",
                        choices = new System.Collections.Generic.List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "ヒントをください！",
                                setFlagId = "ura_final_hint_requested"
                            },
                            new DialogueChoice
                            {
                                choiceText = "自力で頑張ります！",
                                setFlagId = "ura_declined_hint",
                                favorabilityChange = 10
                            }
                        }
                    }
                }
            };
        }

        private DialogueData GetAfterHintDialogue()
        {
            return new DialogueData
            {
                dialogueId = "ura_after_hint",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "もうヒントは出し切った！！あとは君次第だ！！",
                        expression = ExpressionType.Excited
                    },
                    new DialogueLine
                    {
                        text = "絶対できる！！信じてるぞ！！！",
                        expression = ExpressionType.Excited
                    }
                }
            };
        }
    }
}
