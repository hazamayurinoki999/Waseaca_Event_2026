using UnityEngine;
using UnityEngine.UI;

namespace EscapeGame.UI
{
    /// <summary>
    /// メニューUI
    /// </summary>
    public class MenuUI : MonoBehaviour
    {
        [Header("ボタン")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        private void Start()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(OnResume);
            }
            if (saveButton != null)
            {
                saveButton.onClick.AddListener(OnSave);
            }
            if (loadButton != null)
            {
                loadButton.onClick.AddListener(OnLoad);
            }
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuit);
            }

            gameObject.SetActive(false);
        }

        private void Update()
        {
            // ESCキーでメニュー開閉
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (gameObject.activeSelf)
                {
                    OnResume();
                }
                else
                {
                    UIManager.Instance?.ShowMenu();
                }
            }
        }

        private void OnResume()
        {
            UIManager.Instance?.HideMenu();
        }

        private void OnSave()
        {
            Core.GameManager.Instance?.SaveGame();
            Debug.Log("[Menu] ゲームをセーブしました");
        }

        private void OnLoad()
        {
            Core.GameManager.Instance?.LoadGame();
        }

        private void OnQuit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
