using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace EscapeGame.Scenes
{
    /// <summary>
    /// タイトル画面コントローラー
    /// </summary>
    public class TitleSceneController : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button quitButton;

        [Header("演出")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeTime = 1f;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioClip titleBGM;

        private void Start()
        {
            if (titleText != null)
            {
                titleText.text = "60分後の無限居残り";
            }
            if (subtitleText != null)
            {
                subtitleText.text = "〜塾に迷い込んだ放課後〜";
            }

            if (newGameButton != null)
            {
                newGameButton.onClick.AddListener(OnNewGameClick);
            }
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClick);
                continueButton.interactable = PlayerPrefs.HasKey("SaveData");
            }
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClick);
            }

            if (bgmSource != null && titleBGM != null)
            {
                bgmSource.clip = titleBGM;
                bgmSource.loop = true;
                bgmSource.Play();
            }

            StartCoroutine(FadeIn());
        }

        private void OnNewGameClick()
        {
            Debug.Log("New Game Button Clicked!");
            StartCoroutine(StartNewGame());
        }

        private IEnumerator StartNewGame()
        {
            yield return FadeOut();
            PlayerPrefs.DeleteKey("SaveData");
            SceneManager.LoadScene("MainGame");
        }

        private void OnContinueClick()
        {
            StartCoroutine(ContinueGame());
        }

        private IEnumerator ContinueGame()
        {
            yield return FadeOut();
            SceneManager.LoadScene("MainGame");
        }

        private void OnQuitClick()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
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
}
