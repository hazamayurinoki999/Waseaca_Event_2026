using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using EscapeGame.Camera;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// マップ切り替え（ワープ）を制御するスクリプト (v3.33)
    /// - 暗転フェードイン/アウト
    /// - 速度リセットによる落下防止
    /// - カメラモードの切り替え
    /// </summary>
    public class RoomPortal : MonoBehaviour
    {
        [Header("Target Location")]
        public Transform targetPoint;
        public bool useFade = true;
        public bool isEnteringRoom = false;

        [Header("Interaction")]
        public float interactionDistance = 2.5f;

        [Header("Fade Settings")]
        public float fadeDuration = 0.8f;

        private Transform playerTransform;
        private bool isTeleporting = false;
        private static Image fadeImage; // 全ポータルで共有

        void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;

            if (useFade && fadeImage == null)
                CreateFadePanel();
        }

        void Update()
        {
            if (isTeleporting || playerTransform == null || targetPoint == null) return;

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance <= interactionDistance && Input.GetMouseButtonDown(0))
            {
                StartCoroutine(TeleportRoutine());
            }
        }

        private static void CreateFadePanel()
        {
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                var canvasObj = new GameObject("FadeCanvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 999;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            var panelObj = new GameObject("FadePanel");
            panelObj.transform.SetParent(canvas.transform, false);

            fadeImage = panelObj.AddComponent<Image>();
            fadeImage.color = new Color(0, 0, 0, 0);
            fadeImage.raycastTarget = false;

            var rt = panelObj.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        IEnumerator TeleportRoutine()
        {
            isTeleporting = true;

            // 暗転（フェードアウト）
            if (useFade && fadeImage != null)
                yield return StartCoroutine(Fade(0f, 1f));
            else
                yield return new WaitForSeconds(0.2f);

            // 1. プレイヤーを移動
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            playerTransform.position = targetPoint.position;
            playerTransform.rotation = targetPoint.rotation;

            var pc = playerTransform.GetComponent<EscapeGame.Player.PlayerController3D>();
            if (pc != null) pc.ResetVelocity();

            if (cc != null) cc.enabled = true;

            // 2. カメラ切替
            var camMan = UnityEngine.Camera.main?.GetComponent<CameraManager>();
            if (camMan != null)
            {
                if (isEnteringRoom)
                    camMan.SwitchToClassroom();
                else
                    camMan.SwitchToHallway();
            }

            yield return new WaitForSeconds(0.3f);

            // フェードイン（明転）
            if (useFade && fadeImage != null)
                yield return StartCoroutine(Fade(1f, 0f));
            else
                yield return new WaitForSeconds(0.2f);

            isTeleporting = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float a = Mathf.Lerp(from, to, elapsed / fadeDuration);
                fadeImage.color = new Color(0, 0, 0, a);
                yield return null;
            }
            fadeImage.color = new Color(0, 0, 0, to);
        }

        void OnDrawGizmos()
        {
            if (targetPoint != null)
            {
                Gizmos.color = isEnteringRoom ? Color.yellow : Color.cyan;
                Gizmos.DrawLine(transform.position, targetPoint.position);
                Gizmos.DrawWireSphere(targetPoint.position, 0.5f);
            }
        }
    }
}
