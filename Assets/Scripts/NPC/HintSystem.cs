using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace EscapeGame.NPC
{
    public class HintSystem : MonoBehaviour
    {
        public static HintSystem Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private Text hintText;
        [SerializeField] private GameObject hintPanel;

        [Header("Mizohata Teacher Data")]
        [SerializeField] private List<string> randomHints = new List<string>()
        {
            "ふむ、その問題集の角を見てごらん。",
            "物理の法則を思い出せば、あの浮いた机も動かせるはずだ。",
            "焦りは禁物だよ。論理的に考えれば道は開ける。",
            "この空間は11時59分で止まっている……面白い現象だね。",
            "君なら解けるはずだ。深呼吸をしてごらん。"
        };

        private void Awake()
        {
            if (Instance == null) Instance = this;
            if (hintPanel != null) hintPanel.SetActive(false);
        }

        public void ShowHint()
        {
            if (hintPanel != null) hintPanel.SetActive(true);
            if (hintText != null)
            {
                // Simple random hint for now
                if (randomHints.Count > 0)
                {
                    string hint = randomHints[Random.Range(0, randomHints.Count)];
                    hintText.text = $"溝畑先生: 「{hint}」";
                    Debug.Log($"Hint Displayed: {hint}");
                }
            }
        }

        public void ShowSpecificHint(string message)
        {
            if (hintPanel != null) hintPanel.SetActive(true);
            if (hintText != null)
            {
                hintText.text = $"溝畑先生: 「{message}」";
            }
        }

        public void HideHint()
        {
            if (hintPanel != null) hintPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Legacy Hint Data structure to support existing NPC system
    /// </summary>
    [System.Serializable]
    public class HintData
    {
        public string puzzleId;
        public int hintLevel;
        public HintType type;
        public string speakerNpcId;
        [TextArea(2, 4)] public string hintText;
    }

    public enum HintType
    {
        Perspective,
        Target,
        Direction
    }
}
