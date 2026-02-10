using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace EscapeGame.UI
{
    /// <summary>
    /// パズルUI表示
    /// </summary>
    public class PuzzleUI : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private GameObject puzzlePanel;
        [SerializeField] private Text puzzleNameText;
        [SerializeField] private Text puzzleQuestionText;

        [Header("入力")]
        [SerializeField] private InputField answerInput;
        [SerializeField] private Button submitButton;
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private GameObject choiceButtonPrefab;

        [Header("フィードバック")]
        [SerializeField] private Text feedbackText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button hintButton;

        private Puzzle.PuzzleBase currentPuzzle;
        private string currentPuzzleId;
        private System.Action<bool> onAnswerSubmitted;

        private void Start()
        {
            if (puzzlePanel != null)
            {
                puzzlePanel.SetActive(false);
            }

            if (submitButton != null)
            {
                submitButton.onClick.AddListener(OnSubmitClick);
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }

            if (hintButton != null)
            {
                hintButton.onClick.AddListener(OnHintClick);
            }
        }

        public void Show(Puzzle.PuzzleBase puzzle)
        {
            currentPuzzle = puzzle;

            if (puzzlePanel != null) puzzlePanel.SetActive(true);
            if (puzzleNameText != null) puzzleNameText.text = puzzle.DisplayName;
            if (puzzleQuestionText != null) puzzleQuestionText.text = puzzle.Question;
            if (feedbackText != null) feedbackText.text = "";
            if (answerInput != null) answerInput.text = "";

            ClearChoices();
        }

        public void ShowWithId(string puzzleId, string question)
        {
            currentPuzzleId = puzzleId;

            if (puzzlePanel != null) puzzlePanel.SetActive(true);
            if (puzzleNameText != null) puzzleNameText.text = "謎解き";
            if (puzzleQuestionText != null) puzzleQuestionText.text = question;
            if (feedbackText != null) feedbackText.text = "";
            if (answerInput != null) answerInput.text = "";

            ClearChoices();
        }

        public void ShowMultipleChoice(string question, List<string> choices)
        {
            if (puzzlePanel != null) puzzlePanel.SetActive(true);
            if (puzzleQuestionText != null) puzzleQuestionText.text = question;
            if (answerInput != null) answerInput.gameObject.SetActive(false);

            ClearChoices();

            foreach (var choice in choices)
            {
                if (choiceButtonPrefab != null && choicesContainer != null)
                {
                    var buttonObj = Instantiate(choiceButtonPrefab, choicesContainer);
                    var button = buttonObj.GetComponent<Button>();
                    var buttonText = buttonObj.GetComponentInChildren<Text>();

                    if (buttonText != null)
                    {
                        buttonText.text = choice;
                    }

                    if (button != null)
                    {
                        var choiceCopy = choice;
                        button.onClick.AddListener(() => OnChoiceSelected(choiceCopy));
                    }
                }
            }
        }

        private void ClearChoices()
        {
            if (choicesContainer != null)
            {
                foreach (Transform child in choicesContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        private void OnSubmitClick()
        {
            if (answerInput == null) return;

            string answer = answerInput.text.Trim();
            if (string.IsNullOrEmpty(answer)) return;

            bool isCorrect = false;

            if (currentPuzzle != null)
            {
                isCorrect = currentPuzzle.TryAnswer(answer);
            }
            else if (!string.IsNullOrEmpty(currentPuzzleId))
            {
                var puzzleLoader = FindFirstObjectByType<Puzzle.PuzzleLoader>();
                if (puzzleLoader != null)
                {
                    isCorrect = puzzleLoader.CheckAnswer(currentPuzzleId, answer);
                }
            }

            ShowFeedback(isCorrect);

            if (onAnswerSubmitted != null)
            {
                onAnswerSubmitted.Invoke(isCorrect);
            }
        }

        private void OnChoiceSelected(string choice)
        {
            bool isCorrect = false;

            if (currentPuzzle != null)
            {
                isCorrect = currentPuzzle.TryAnswer(choice);
            }

            ShowFeedback(isCorrect);
        }

        private void ShowFeedback(bool isCorrect)
        {
            if (feedbackText != null)
            {
                if (isCorrect)
                {
                    feedbackText.text = "正解！";
                    feedbackText.color = Color.green;
                }
                else
                {
                    feedbackText.text = "不正解...";
                    feedbackText.color = Color.red;
                }
            }

            if (isCorrect)
            {
                Invoke("Close", 1.5f);
            }
        }

        private void OnHintClick()
        {
            Debug.Log("[PuzzleUI] ヒントを要求");
            // ヒントシステムと連携
        }

        public void Close()
        {
            if (puzzlePanel != null)
            {
                puzzlePanel.SetActive(false);
            }
            currentPuzzle = null;
            currentPuzzleId = null;
        }
    }
}
