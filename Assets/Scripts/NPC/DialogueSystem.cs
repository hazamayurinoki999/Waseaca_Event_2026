using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.NPC
{
    /// <summary>
    /// 会話システム
    /// テキスト表示速度制御、選択肢対応
    /// </summary>
    public class DialogueSystem : MonoBehaviour
    {
        [Header("表示設定")]
        [SerializeField] private float baseTextSpeed = 0.05f; // 1文字あたりの秒数
        [SerializeField] private float fastTextSpeed = 0.01f; // 早口モード
        [SerializeField] private float instantTextSpeed = 0.001f; // 塩澤先生（超早口）

        private NPCBase currentSpeaker;
        private DialogueData currentDialogue;
        private int currentLineIndex;
        private bool isDisplayingText;
        private Coroutine textDisplayCoroutine;

        public event Action<NPCBase, string> OnDialogueStart;
        public event Action<string, float> OnTextDisplay; // テキスト、表示速度
        public event Action<List<DialogueChoice>> OnChoicesDisplay;
        public event Action OnDialogueEnd;

        /// <summary>
        /// 会話開始
        /// </summary>
        public void StartDialogue(NPCBase speaker, DialogueData dialogue)
        {
            currentSpeaker = speaker;
            currentDialogue = dialogue;
            currentLineIndex = 0;

            Core.GameManager.Instance?.PauseGame(); // タイマー一時停止
            OnDialogueStart?.Invoke(speaker, dialogue.dialogueId);
            
            DisplayNextLine();
        }

        /// <summary>
        /// 外部からのインタラクション（クリック等）
        /// </summary>
        public void OnInteraction()
        {
            if (currentDialogue == null) return;

            if (isDisplayingText)
            {
                SkipTextDisplay();
            }
            else
            {
                DisplayNextLine();
            }
        }

        /// <summary>
        /// 次の行を表示
        /// </summary>
        public void DisplayNextLine()
        {
            if (currentDialogue == null || currentLineIndex >= currentDialogue.lines.Count)
            {
                EndDialogue();
                return;
            }

            if (isDisplayingText)
            {
                // テキスト表示中ならスキップ
                SkipTextDisplay();
                return;
            }

            var line = currentDialogue.lines[currentLineIndex];
            currentLineIndex++;

            // 表情変更
            if (line.expression != ExpressionType.Normal)
            {
                currentSpeaker?.SetExpression(line.expression);
            }

            // テキスト速度決定
            float speed = GetTextSpeed(currentSpeaker);
            
            // 時間遅延アイテム使用中は塩澤先生も通常速度
            if (currentSpeaker?.NPCId == "shiozawa" && IsTimeSlowActive())
            {
                speed = baseTextSpeed;
            }

            textDisplayCoroutine = StartCoroutine(DisplayTextRoutine(line.text, speed));
        }

        private IEnumerator DisplayTextRoutine(string text, float speed)
        {
            isDisplayingText = true;
            string displayedText = "";

            foreach (char c in text)
            {
                displayedText += c;
                OnTextDisplay?.Invoke(displayedText, speed);
                yield return new WaitForSecondsRealtime(speed);
            }

            isDisplayingText = false;
            
            // 選択肢があれば表示
            if (currentLineIndex < currentDialogue.lines.Count)
            {
                var nextLine = currentDialogue.lines[currentLineIndex];
                if (nextLine.choices != null && nextLine.choices.Count > 0)
                {
                    OnChoicesDisplay?.Invoke(nextLine.choices);
                }
            }
        }

        private void SkipTextDisplay()
        {
            if (textDisplayCoroutine != null)
            {
                StopCoroutine(textDisplayCoroutine);
            }
            
            if (currentLineIndex > 0 && currentLineIndex <= currentDialogue.lines.Count)
            {
                var line = currentDialogue.lines[currentLineIndex - 1];
                OnTextDisplay?.Invoke(line.text, 0f);
            }
            
            isDisplayingText = false;
        }

        /// <summary>
        /// 選択肢を選択
        /// </summary>
        public void SelectChoice(int choiceIndex)
        {
            if (currentLineIndex >= currentDialogue.lines.Count) return;
            
            var line = currentDialogue.lines[currentLineIndex];
            if (line.choices == null || choiceIndex >= line.choices.Count) return;

            var choice = line.choices[choiceIndex];
            
            // 効果を適用
            ApplyChoiceEffect(choice);
            
            // 次の行へ進む
            if (!string.IsNullOrEmpty(choice.jumpToDialogueId))
            {
                // 別の会話にジャンプ
                // TODO: 会話データのロードと開始
            }
            else
            {
                currentLineIndex++;
                DisplayNextLine();
            }
        }

        private void ApplyChoiceEffect(DialogueChoice choice)
        {
            var flagManager = Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>();
            
            if (!string.IsNullOrEmpty(choice.setFlagId))
            {
                flagManager?.SetFlag(choice.setFlagId, true);
            }
            
            if (choice.favorabilityChange != 0 && currentSpeaker != null)
            {
                flagManager?.AddFavorability(currentSpeaker.NPCId, choice.favorabilityChange);
            }
        }

        private void EndDialogue()
        {
            currentSpeaker?.SetExpression(ExpressionType.Normal);
            OnDialogueEnd?.Invoke();
            Core.GameManager.Instance?.ResumeGame(); // タイマー再開

            currentSpeaker = null;
            currentDialogue = null;
        }

        private float GetTextSpeed(NPCBase speaker)
        {
            if (speaker == null) return baseTextSpeed;

            // NPCDataからtalkSpeedを取得
            // talkSpeed: 0-100, 100が最速（塩澤先生）
            var npcData = speaker.GetComponent<NPCBase>()?.GetType()
                .GetField("npcData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .GetValue(speaker) as NPCData;

            if (npcData == null) return baseTextSpeed;

            if (npcData.talkSpeed >= 90) return instantTextSpeed;
            if (npcData.talkSpeed >= 70) return fastTextSpeed;
            return baseTextSpeed;
        }

        private bool IsTimeSlowActive()
        {
            var flagManager = Core.GameManager.Instance?.GetComponentInChildren<Core.FlagManager>();
            return flagManager?.GetFlag("item_time_slow_active") ?? false;
        }
    }

    /// <summary>
    /// 会話データ
    /// </summary>
    [Serializable]
    public class DialogueData
    {
        public string dialogueId;
        public string speakerNpcId;
        public List<DialogueLine> lines = new List<DialogueLine>();
    }

    [Serializable]
    public class DialogueLine
    {
        [TextArea(2, 4)]
        public string text;
        public ExpressionType expression = ExpressionType.Normal;
        public List<DialogueChoice> choices;
    }

    [Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public string setFlagId;
        public int favorabilityChange;
        public string jumpToDialogueId;
    }
}
