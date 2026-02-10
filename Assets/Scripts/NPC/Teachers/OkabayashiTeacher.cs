using UnityEngine;
using EscapeGame.Core;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 岡林先生 - ナビゲーター
    /// 文系/男性/45歳/どこにでもいる
    /// 次にすべき行動の示唆、他NPCへの誘導
    /// </summary>
    public class OkabayashiTeacher : NPCBase
    {
        [Header("岡林先生固有設定")]
        [SerializeField] private float checkInterval = 5f; // 進行状況チェック間隔

        private float lastCheckTime;

        protected override void Start()
        {
            base.Start();
        }

        private void Update()
        {
            // 定期的にプレイヤーの進行状況をチェック
            if (Time.time - lastCheckTime > checkInterval)
            {
                lastCheckTime = Time.time;
                // ナビゲーション更新ロジック
            }
        }

        public override bool CanInteract()
        {
            return true; // 常に話しかけられる
        }

        public override bool CanProvideHint(string puzzleId)
        {
            return true; // 常にヒント提供可能（ナビゲーター役）
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Direction,
                hintText = GetNavigationHint(),
                speakerNpcId = NPCId
            };
        }

        /// <summary>
        /// 現在の進行状況に基づいたナビゲーションヒントを生成
        /// </summary>
        private string GetNavigationHint()
        {
            // 各フラグをチェックして適切なナビゲーションを提供
            var hints = new List<string>();

            // 宿題関連
            if (!(flagManager?.GetFlag("submitted_item_homework") ?? false))
            {
                if (flagManager?.GetFlag("item_homework") ?? false)
                {
                    hints.Add("宿題を持っているなら、河野先生に渡してみては？");
                }
                else
                {
                    hints.Add("まだ宿題を見つけていないようだね。教室を探してみて。");
                }
            }

            // 数学パズル関連
            if (!(flagManager?.GetFlag("puzzle_completed_puzzle_math_challenge") ?? false))
            {
                int mathClues = 0;
                if (flagManager?.GetFlag("info_math_clue_1") ?? false) mathClues++;
                if (flagManager?.GetFlag("info_math_clue_2") ?? false) mathClues++;
                if (flagManager?.GetFlag("info_math_clue_3") ?? false) mathClues++;
                
                if (mathClues < 3)
                {
                    hints.Add($"渡辺先生の数学問題に挑戦するには、情報があと{3 - mathClues}つ必要だよ。");
                }
                else
                {
                    hints.Add("数学の情報が揃ったね！渡辺先生に挑戦してみよう！");
                }
            }

            // 塩澤先生関連
            if (!(flagManager?.GetFlag("item_time_slow_active") ?? false) && 
                !(flagManager?.GetFlag("talked_to_shiozawa_slow") ?? false))
            {
                hints.Add("校長先生は早口で何を言っているか分からないね…時間を遅くするアイテムが必要かも。");
            }

            // デフォルト
            if (hints.Count == 0)
            {
                hints.Add("順調に進んでいるね。この調子で頑張って！");
            }

            // ランダムに1つ返す
            return hints[Random.Range(0, hints.Count)];
        }

        protected override DialogueData GetCurrentDialogue()
        {
            string navigationAdvice = GetNavigationHint();

            return new DialogueData
            {
                dialogueId = "okabayashi_navigation",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = "おや、また会ったね。",
                        expression = ExpressionType.Normal
                    },
                    new DialogueLine
                    {
                        text = navigationAdvice,
                        expression = ExpressionType.Thinking
                    },
                    new DialogueLine
                    {
                        text = "困ったらいつでも聞いてくれ。どこにでもいるから。",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
