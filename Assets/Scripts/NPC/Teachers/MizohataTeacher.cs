using UnityEngine;
using EscapeGame.Core;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 溝畑先生 - 常時サポート役
    /// 理系/優しい
    /// 詰み防止の最重要キャラクター
    /// </summary>
    public class MizohataTeacher : NPCBase
    {
        [Header("溝畑先生固有設定")]
        [SerializeField] private int requiredWrongAttempts = 3;
        [SerializeField] private float supportTimeThreshold = 20f * 60f; // 残り20分

        private bool hasAppearedForSupport;

        protected override void Start()
        {
            base.Start();
            
            // タイマーイベント購読
            if (timerSystem != null)
            {
                timerSystem.OnTimeWarning20Min += OnTimeWarning;
            }

            // 誤答イベント購読
            if (flagManager != null)
            {
                flagManager.OnPuzzleAttempt += OnPuzzleAttempt;
            }
        }

        private void OnDestroy()
        {
            if (timerSystem != null)
            {
                timerSystem.OnTimeWarning20Min -= OnTimeWarning;
            }
            if (flagManager != null)
            {
                flagManager.OnPuzzleAttempt -= OnPuzzleAttempt;
            }
        }

        private void OnTimeWarning()
        {
            // 残り20分以下で出現可能に
            Debug.Log("[溝畑先生] 残り時間が少なくなってきましたね。何か困っていることはありますか？");
        }

        private void OnPuzzleAttempt(string puzzleId, int attempts)
        {
            if (attempts >= requiredWrongAttempts && !hasAppearedForSupport)
            {
                AppearForSupport(puzzleId);
            }
        }

        private void AppearForSupport(string puzzleId)
        {
            hasAppearedForSupport = true;
            Debug.Log($"[溝畑先生] {puzzleId}で苦戦しているようですね。少しだけヒントを出しましょうか？");
            // UI表示やアニメーションをトリガー
        }

        public override bool CanProvideHint(string puzzleId)
        {
            // 条件: 3回以上誤答 OR 残り20分以下
            int attempts = flagManager?.GetPuzzleAttempts(puzzleId) ?? 0;
            float remainingTime = timerSystem?.RemainingTime ?? float.MaxValue;

            return attempts >= requiredWrongAttempts || remainingTime <= supportTimeThreshold;
        }

        public override HintData GetHint(string puzzleId, int hintLevel)
        {
            // 溝畑先生のヒントは「考え方・視点の示唆」のみ
            return new HintData
            {
                puzzleId = puzzleId,
                hintLevel = hintLevel,
                type = HintType.Perspective,
                hintText = GetMizohataHintText(puzzleId, hintLevel),
                speakerNpcId = NPCId
            };
        }

        private string GetMizohataHintText(string puzzleId, int level)
        {
            // 実際のヒント内容はデータから読み込む
            return level switch
            {
                1 => "んー、もう一回よく見てみなよ。なんか見落としてない？",
                2 => "視点を変えてみるのがコツかな。",
                3 => "大丈夫、キミなら解けるよ。もうちょっとだけ粘ってみよう。",
                _ => "焦んなくていいよ。ゆっくり行こう。"
            };
        }

        protected override DialogueData GetCurrentDialogue()
        {
            // 状況に応じた会話を返す
            return new DialogueData
            {
                dialogueId = "mizohata_default",
                speakerNpcId = NPCId,
                lines = new System.Collections.Generic.List<DialogueLine>
                {
                    new DialogueLine 
                    { 
                        text = "なんか困ったことある？いつでも言ってよ。",
                        expression = ExpressionType.Happy
                    }
                }
            };
        }
    }
}
