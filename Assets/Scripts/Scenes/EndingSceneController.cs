using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

namespace EscapeGame.Scenes
{
    /// <summary>
    /// エンディング画面コントローラー
    /// </summary>
    public class EndingSceneController : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private Text endingTitleText;
        [SerializeField] private Text endingMessageText;
        [SerializeField] private Text clearTimeText;
        [SerializeField] private Image endingImage;
        [SerializeField] private Button titleButton;

        [Header("演出")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeTime = 1f;
        [SerializeField] private AudioSource bgmSource;

        private void Start()
        {
            EndingType endingType = (EndingType)PlayerPrefs.GetInt("EndingType", 0);
            float clearTime = PlayerPrefs.GetFloat("ClearTime", 0f);

            ShowEnding(endingType, clearTime);

            if (titleButton != null)
            {
                titleButton.onClick.AddListener(OnTitleClick);
            }

            StartCoroutine(FadeIn());
        }

        private void ShowEnding(EndingType type, float clearTime)
        {
            string title = "";
            string message = "";

            switch (type)
            {
                case EndingType.TrueEnd:
                    title = "TRUE END - 完全脱出！";
                    message = "おめでとう！\n見事、全ての謎を解いて塾から脱出した！\n\n溝畑先生「やったね！君なら絶対できると信じてたよ！」";
                    break;
                case EndingType.NormalEnd:
                    title = "NORMAL END - 脱出成功";
                    message = "なんとか時間内に脱出できた！\nでも、いくつかの謎は解けないままだった...\n\n溝畑先生「よく頑張ったね。またいつでもおいで。」";
                    break;
                case EndingType.BadEnd:
                    title = "BAD END - タイムオーバー";
                    message = "時間切れ...\n脱出は失敗に終わった。\n\n溝畑先生「残念...でも大丈夫、もう一度挑戦しよう！」";
                    break;
            }

            if (endingTitleText != null) endingTitleText.text = title;
            if (endingMessageText != null) endingMessageText.text = message;

            if (clearTimeText != null)
            {
                if (type != EndingType.BadEnd)
                {
                    int minutes = Mathf.FloorToInt(clearTime / 60f);
                    int seconds = Mathf.FloorToInt(clearTime % 60f);
                    clearTimeText.text = string.Format("クリアタイム: {0:00}:{1:00}", minutes, seconds);
                    clearTimeText.gameObject.SetActive(true);
                }
                else
                {
                    clearTimeText.gameObject.SetActive(false);
                }
            }
        }

        private void OnTitleClick()
        {
            StartCoroutine(ReturnToTitle());
        }

        private IEnumerator ReturnToTitle()
        {
            yield return FadeOut();
            SceneManager.LoadScene("Title");
        }

        private IEnumerator FadeIn()
        {
            if (fadePanel == null) yield break;
            fadePanel.alpha = 1f;
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                fadePanel.alpha = 1f - (elapsed / fadeTime);
                yield return null;
            }
            fadePanel.alpha = 0f;
        }

        private IEnumerator FadeOut()
        {
            if (fadePanel == null) yield break;
            fadePanel.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                fadePanel.alpha = elapsed / fadeTime;
                yield return null;
            }
            fadePanel.alpha = 1f;
        }
    }

    public enum EndingType
    {
        TrueEnd,
        NormalEnd,
        BadEnd
    }
}
