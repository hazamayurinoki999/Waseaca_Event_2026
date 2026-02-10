using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace EscapeGame.UI
{
    /// <summary>
    /// タイマーUI表示
    /// </summary>
    public class TimerUI : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private Text timerText;
        [SerializeField] private Image timerBackground;
        [SerializeField] private Image warningOverlay;

        [Header("色設定")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color warningColor = Color.yellow;
        [SerializeField] private Color criticalColor = Color.red;

        [Header("エフェクト")]
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseMinScale = 0.95f;
        [SerializeField] private float pulseMaxScale = 1.05f;

        private Core.TimerSystem timerSystem;
        private bool isPulsing = false;
        private float currentWarningLevel = 0f;

        private void Start()
        {
            timerSystem = FindFirstObjectByType<Core.TimerSystem>();
            
            if (timerSystem != null)
            {
                timerSystem.OnTimeUpdate += UpdateTimerDisplay;
                timerSystem.OnTimeWarning20Min += OnWarning20;
                timerSystem.OnTimeWarning10Min += OnWarning10;
                timerSystem.OnTimeCritical5Min += OnCritical5;
            }

            if (warningOverlay != null)
            {
                warningOverlay.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (timerSystem != null)
            {
                timerSystem.OnTimeUpdate -= UpdateTimerDisplay;
                timerSystem.OnTimeWarning20Min -= OnWarning20;
                timerSystem.OnTimeWarning10Min -= OnWarning10;
                timerSystem.OnTimeCritical5Min -= OnCritical5;
            }
        }

        private void Update()
        {
            if (isPulsing && timerText != null)
            {
                float scale = Mathf.Lerp(pulseMinScale, pulseMaxScale, 
                    (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
                timerText.transform.localScale = Vector3.one * scale;
            }
        }

        private void UpdateTimerDisplay(float remainingTime)
        {
            if (timerText == null) return;

            int minutes = Mathf.FloorToInt(remainingTime / 60f);
            int seconds = Mathf.FloorToInt(remainingTime % 60f);
            
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        private void OnWarning20()
        {
            currentWarningLevel = 1f;
            if (timerText != null) timerText.color = warningColor;
        }

        private void OnWarning10()
        {
            currentWarningLevel = 2f;
            if (timerText != null) timerText.color = warningColor;
            isPulsing = true;
        }

        private void OnCritical5()
        {
            currentWarningLevel = 3f;
            if (timerText != null) timerText.color = criticalColor;
            isPulsing = true;

            if (warningOverlay != null)
            {
                warningOverlay.gameObject.SetActive(true);
                StartCoroutine(FlashWarning());
            }
        }

        private IEnumerator FlashWarning()
        {
            while (currentWarningLevel >= 3f)
            {
                if (warningOverlay != null)
                {
                    var color = warningOverlay.color;
                    color.a = (Mathf.Sin(Time.time * 4f) + 1f) / 4f;
                    warningOverlay.color = color;
                }
                yield return null;
            }
        }
    }
}
