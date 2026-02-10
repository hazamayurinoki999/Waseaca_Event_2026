using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace EscapeGame.UI
{
    /// <summary>
    /// 会話UI表示
    /// </summary>
    /// <summary>
    /// 会話UI表示 (View)
    /// DialogueSystem (Model/Controller) からのイベントを監視し表示を更新する
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Text speakerNameText;
        [SerializeField] private Text dialogueText;
        [SerializeField] private Image speakerPortrait;
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private GameObject choiceButtonPrefab;

        // 全画面ボタン（透明）でクリック進行を受け付ける
        [SerializeField] private Button panelClickButton;

        private NPC.DialogueSystem dialogueSystem;

        private void Start()
        {
            dialogueSystem = FindFirstObjectByType<NPC.DialogueSystem>();
            
            if (dialogueSystem != null)
            {
                dialogueSystem.OnDialogueStart += HandleDialogueStart;
                dialogueSystem.OnTextDisplay += HandleTextDisplay;
                dialogueSystem.OnChoicesDisplay += HandleChoicesDisplay;
                dialogueSystem.OnDialogueEnd += HandleDialogueEnd;
            }

            if (panelClickButton != null)
            {
                panelClickButton.onClick.AddListener(OnPanelClick);
            }
            // If panelClickButton is missing, try adding listener to dialoguePanel if it has a Button component, 
            // or we assume the user sets it up in Inspector.
            // For safety, let's try to get Button from dialoguePanel if panelClickButton is null.
            if (panelClickButton == null && dialoguePanel != null)
            {
                panelClickButton = dialoguePanel.GetComponent<Button>();
                if (panelClickButton != null) panelClickButton.onClick.AddListener(OnPanelClick);
            }

            Hide(); // Initial Hide
        }

        private void OnDestroy()
        {
            if (dialogueSystem != null)
            {
                dialogueSystem.OnDialogueStart -= HandleDialogueStart;
                dialogueSystem.OnTextDisplay -= HandleTextDisplay;
                dialogueSystem.OnChoicesDisplay -= HandleChoicesDisplay;
                dialogueSystem.OnDialogueEnd -= HandleDialogueEnd;
            }
        }

        private void HandleDialogueStart(NPC.NPCBase speaker, string dialogueId)
        {
            Show();
            if (speakerNameText != null) speakerNameText.text = speaker.DisplayName;
            // Portrait logic if available
            if (dialogueText != null) dialogueText.text = "";
            ClearChoices();
        }

        private void HandleTextDisplay(string text, float speed)
        {
            if (dialogueText != null) dialogueText.text = text;
        }

        private void HandleChoicesDisplay(List<NPC.DialogueChoice> choices)
        {
            ClearChoices();
            foreach (var choice in choices)
            {
                if (choiceButtonPrefab != null && choicesContainer != null)
                {
                    var buttonObj = Instantiate(choiceButtonPrefab, choicesContainer);
                    var buttonText = buttonObj.GetComponentInChildren<Text>();
                    if (buttonText != null) buttonText.text = choice.choiceText;

                    var btn = buttonObj.GetComponent<Button>();
                    if (btn != null)
                    {
                        var c = choice;
                        // Assuming index logic or passing choice object back
                        // DialogueSystem.SelectChoice takes index. We need to know index.
                        int index = choices.IndexOf(choice);
                        btn.onClick.AddListener(() => dialogueSystem.SelectChoice(index));
                    }
                }
            }
        }

        private void HandleDialogueEnd()
        {
            Hide();
        }

        private void OnPanelClick()
        {
            dialogueSystem?.OnInteraction();
        }

        private void Show()
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(true);
        }

        public void Hide()
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }

        private void ClearChoices()
        {
            if (choicesContainer != null)
            {
                foreach (Transform child in choicesContainer) Destroy(child.gameObject);
            }
        }
    }
}
