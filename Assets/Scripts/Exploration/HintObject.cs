using UnityEngine;
using System.Collections.Generic;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// ヒントが書かれた調査オブジェクト
    /// ポスター、メモ、本、黒板など
    /// </summary>
    public class HintObject : InteractableObject
    {
        [Header("ヒント内容")]
        [SerializeField] private List<string> hintTexts = new List<string>();
        [SerializeField] private string relatedPuzzleId;
        [SerializeField] private bool revealOnExamine = true;

        [Header("複数回調査")]
        [SerializeField] private bool hasMultipleStages = false;
        [SerializeField] private int currentStage = 0;

        public override void Examine()
        {
            Debug.Log($"[HintObject] {displayName}を調べた");

            if (hasMultipleStages && currentStage < hintTexts.Count)
            {
                // 段階的にヒントを表示
                string hint = hintTexts[currentStage];
                UI.UIManager.Instance?.ShowHintPanel(displayName, hint);
                
                currentStage++;
                flagManager?.SetFlag($"hint_{objectId}_stage_{currentStage}", true);
            }
            else if (hintTexts.Count > 0)
            {
                // 全ヒントを表示
                string allHints = string.Join("\n\n", hintTexts);
                UI.UIManager.Instance?.ShowHintPanel(displayName, allHints);
            }
            else
            {
                UI.UIManager.Instance?.ShowHintPanel(displayName, description);
            }

            if (!isExamined && revealOnExamine)
            {
                isExamined = true;
                flagManager?.SetFlag($"examined_{objectId}", true);
                
                if (!string.IsNullOrEmpty(relatedPuzzleId))
                {
                    flagManager?.SetFlag($"hint_found_{relatedPuzzleId}", true);
                }
            }
        }

        /// <summary>
        /// 関連パズルのヒントを取得
        /// </summary>
        public List<string> GetHints()
        {
            return hintTexts;
        }
    }
}
