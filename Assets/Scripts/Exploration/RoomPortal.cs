using UnityEngine;
using System.Collections;
using EscapeGame.Camera;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// マップ切り替え（ワープ）を制御するスクリプト (v3.32)
    /// - 速度リセットによる落下防止
    /// - カメラモードの切り替え
    /// </summary>
    public class RoomPortal : MonoBehaviour
    {
        [Header("Target Location")]
        public Transform targetPoint;
        public bool useFade = true;
        public bool isEnteringRoom = false; // trueならRoomカメラへ、falseなら廊下カメラへ

        [Header("Interaction")]
        public float interactionDistance = 2.5f;
        public KeyCode interactionKey = KeyCode.Mouse0;

        private Transform playerTransform;
        private bool isTeleporting = false;

        void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        void Update()
        {
            if (isTeleporting || playerTransform == null || targetPoint == null) return;

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            // マウス左クリック または Eキー など（要件に合わせて）
            // ここでは距離が近くて、クリックされたら
            if (distance <= interactionDistance && Input.GetMouseButtonDown(0))
            {
                // Raycastでクリック対象が自分か確認したほうが良いが、
                // 簡易的に距離判定のみで実装
                StartCoroutine(TeleportRoutine());
            }
        }

        IEnumerator TeleportRoutine()
        {
            isTeleporting = true;

            // TODO: FadeOut

            yield return new WaitForSeconds(0.2f);

            // 1. 移動
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            
            playerTransform.position = targetPoint.position;
            playerTransform.rotation = targetPoint.rotation;

            var pc = playerTransform.GetComponent<EscapeGame.Player.PlayerController3D>();
            if (pc != null) pc.ResetVelocity();

            if (cc != null) cc.enabled = true;

            // 2. カメラ切替
            var camMan = UnityEngine.Camera.main.GetComponent<CameraManager>();
            if (camMan != null)
            {
                if (isEnteringRoom)
                    camMan.SwitchToClassroom();
                else
                    camMan.SwitchToHallway();
            }

            yield return new WaitForSeconds(0.2f);

            // TODO: FadeIn

            isTeleporting = false;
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
