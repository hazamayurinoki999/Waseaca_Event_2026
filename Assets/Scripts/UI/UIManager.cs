using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EscapeGame.UI
{
    /// <summary>
    /// UI全体管理
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI参照")]
        [SerializeField] private TimerUI timerUI;
        [SerializeField] private DialogueUI dialogueUI;
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private PuzzleUI puzzleUI;
        [SerializeField] private MenuUI menuUI;

        [Header("オーバーレイ")]
        [SerializeField] private GameObject fadeOverlay;
        [SerializeField] private GameObject warningOverlay;

        [Header("メッセージ表示")]
        [SerializeField] private GameObject messagePanel;
        [SerializeField] private Text messageText;

        [Header("調査パネル")]
        [SerializeField] private GameObject examinationPanel;
        [SerializeField] private Text examinationText;
        [SerializeField] private Button examinationCloseButton;

        [Header("コンパニオン吹き出し")]
        [SerializeField] private GameObject companionBubble;
        [SerializeField] private Text companionNameText;
        [SerializeField] private Text companionMessageText;

        [Header("ヒントパネル")]
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private Text hintTitleText;
        [SerializeField] private Text hintContentText;

        public static UIManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            var timerSystem = FindFirstObjectByType<Core.TimerSystem>();
            if (timerSystem != null)
            {
                timerSystem.OnTimeWarning20Min += ShowTimeWarning20;
                timerSystem.OnTimeWarning10Min += ShowTimeWarning10;
                timerSystem.OnTimeCritical5Min += ShowTimeCritical5;
            }

            if (examinationCloseButton != null)
            {
                examinationCloseButton.onClick.AddListener(HideExaminationPanel);
            }

            // 初期状態で非表示
            HideAllPanels();
        }

        private void HideAllPanels()
        {
            if (messagePanel != null) messagePanel.SetActive(false);
            if (examinationPanel != null) examinationPanel.SetActive(false);
            if (companionBubble != null) companionBubble.SetActive(false);
            if (hintPanel != null) hintPanel.SetActive(false);
        }

        #region メッセージ表示

        public void ShowMessage(string message, float duration = 2f)
        {
            if (messagePanel != null && messageText != null)
            {
                messageText.text = message;
                messagePanel.SetActive(true);
                CancelInvoke("HideMessage");
                Invoke("HideMessage", duration);
            }
            else
            {
                Debug.Log("[UI] " + message);
            }
        }

        private void HideMessage()
        {
            if (messagePanel != null)
            {
                messagePanel.SetActive(false);
            }
        }

        #endregion

        #region 調査パネル

        public void ShowExaminationPanel(Exploration.InteractableObject obj)
        {
            if (examinationPanel != null && examinationText != null)
            {
                examinationText.text = obj.DisplayName + "\n\n" + obj.GetDescription();
                examinationPanel.SetActive(true);
            }
        }

        public void HideExaminationPanel()
        {
            if (examinationPanel != null)
            {
                examinationPanel.SetActive(false);
            }
        }

        #endregion

        #region コンパニオン吹き出し

        public void ShowCompanionBubble(string name, string message, float duration = 3f)
        {
            if (companionBubble != null)
            {
                if (companionNameText != null) companionNameText.text = name;
                if (companionMessageText != null) companionMessageText.text = message;
                companionBubble.SetActive(true);
                CancelInvoke("HideCompanionBubble");
                Invoke("HideCompanionBubble", duration);
            }
            else
            {
                Debug.Log("[" + name + "] " + message);
            }
        }

        private void HideCompanionBubble()
        {
            if (companionBubble != null)
            {
                companionBubble.SetActive(false);
            }
        }

        #endregion

        #region ヒントパネル

        public void ShowHintPanel(string title, string content)
        {
            if (hintPanel != null)
            {
                if (hintTitleText != null) hintTitleText.text = title;
                if (hintContentText != null) hintContentText.text = content;
                hintPanel.SetActive(true);
            }
        }

        public void HideHintPanel()
        {
            if (hintPanel != null)
            {
                hintPanel.SetActive(false);
            }
        }

        #endregion

        #region パズル入力

        public void ShowPuzzleInput(string puzzleId, string question)
        {
            if (puzzleUI != null)
            {
                puzzleUI.ShowWithId(puzzleId, question);
            }
        }

        #endregion

        #region 画面遷移

        public void ShowDialogue()
        {
            if (dialogueUI != null) dialogueUI.gameObject.SetActive(true);
        }

        public void HideDialogue()
        {
            if (dialogueUI != null) dialogueUI.gameObject.SetActive(false);
        }

        public void ShowInventory()
        {
            if (inventoryUI != null) inventoryUI.Open();
        }

        public void HideInventory()
        {
            if (inventoryUI != null) inventoryUI.Close();
        }

        public void ToggleInventory()
        {
            if (inventoryUI != null) inventoryUI.Toggle();
        }

        public void ShowPuzzle(Puzzle.PuzzleBase puzzle)
        {
            if (puzzleUI != null) puzzleUI.Show(puzzle);
        }

        public void HidePuzzle()
        {
            if (puzzleUI != null) puzzleUI.Close();
        }

        public void ShowMenu()
        {
            if (menuUI != null) menuUI.gameObject.SetActive(true);
            var gameManager = FindFirstObjectByType<Core.GameManager>();
            if (gameManager != null) gameManager.PauseGame();
        }

        public void HideMenu()
        {
            if (menuUI != null) menuUI.gameObject.SetActive(false);
            var gameManager = FindFirstObjectByType<Core.GameManager>();
            if (gameManager != null) gameManager.ResumeGame();
        }

        #endregion

        #region 時間警告演出

        private void ShowTimeWarning20()
        {
            Debug.Log("[UI] 残り20分警告表示");
        }

        private void ShowTimeWarning10()
        {
            Debug.Log("[UI] 残り10分警告表示");
        }

        private void ShowTimeCritical5()
        {
            Debug.Log("[UI] 残り5分緊急警告表示");
            if (warningOverlay != null)
            {
                warningOverlay.SetActive(true);
            }
        }

        #endregion

        #region 画面効果

        public void FadeIn(float duration = 1f)
        {
            if (fadeOverlay != null)
            {
                // フェードイン処理
            }
        }

        public void FadeOut(float duration = 1f)
        {
            if (fadeOverlay != null)
            {
                // フェードアウト処理
            }
        }

        #endregion
    }
}
