using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace EscapeGame.Scenes
{
    /// <summary>
    /// オープニング演出コントローラー
    /// </summary>
    public class OpeningController : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private CanvasGroup openingPanel;
        [SerializeField] private Text narratorText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button skipButton;

        [Header("設定")]
        [SerializeField] private float textSpeed = 0.05f;
        [SerializeField] private float waitBetweenLines = 1.5f;
        [SerializeField] private float fadeTime = 1f;

        private string[] openingTexts = new string[]
        {
            "放課後——",
            "いつものように塾に来たはずだった...",
            "しかし、何かがおかしい。",
            "玄関のドアには見たことのない暗証番号ロック。\n時計は動いているのに、外の景色は止まったまま。",
            "「大丈夫、僕がついているから。」",
            "振り向くと、そこには溝畑先生が立っていた。",
            "「ここから出るには、塾中の謎を解く必要があるんだ。\n制限時間は60分。一緒に頑張ろう。」",
            "こうして、君の奇妙な脱出劇が始まった——"
        };

        private int currentIndex = 0;
        private bool isSkipping = false;

        private void Start()
        {
            if (skipButton != null)
            {
                skipButton.onClick.AddListener(SkipOpening);
            }

            StartCoroutine(PlayOpening());
        }

        private IEnumerator PlayOpening()
        {
            yield return new WaitForSeconds(0.5f);

            foreach (string text in openingTexts)
            {
                if (isSkipping) break;

                yield return DisplayText(text);
                yield return new WaitForSeconds(waitBetweenLines);
                currentIndex++;
            }

            EndOpening();
        }

        private IEnumerator DisplayText(string text)
        {
            if (narratorText == null) yield break;

            narratorText.text = "";
            
            foreach (char c in text)
            {
                if (isSkipping)
                {
                    narratorText.text = text;
                    yield break;
                }

                narratorText.text += c;
                yield return new WaitForSeconds(textSpeed);
            }
        }

        private void SkipOpening()
        {
            isSkipping = true;
            EndOpening();
        }

        private void EndOpening()
        {
            StartCoroutine(FadeOutAndStart());
        }

        private IEnumerator FadeOutAndStart()
        {
            if (openingPanel != null)
            {
                float elapsed = 0f;
                while (elapsed < fadeTime)
                {
                    elapsed += Time.deltaTime;
                    openingPanel.alpha = 1f - (elapsed / fadeTime);
                    yield return null;
                }
                openingPanel.gameObject.SetActive(false);
            }

            // ゲーム開始
            var gameManager = FindFirstObjectByType<Core.GameManager>();
            if (gameManager != null)
            {
                gameManager.StartNewGame();
            }
        }
    }
}
