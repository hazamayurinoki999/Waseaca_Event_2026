using UnityEngine;

namespace EscapeGame.Camera
{
    /// <summary>
    /// 教室内カメラコントローラー
    /// - マウスホイール: ズームイン・アウト
    /// - 右クリックドラッグ: プレイヤー周りをオービット回転
    /// </summary>
    public class RoomCameraController : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;

        [Header("Zoom")]
        public float zoomSpeed = 3f;
        public float minDistance = 3f;
        public float maxDistance = 15f;
        public float currentDistance = 8f;

        [Header("Orbit")]
        public float orbitSpeed = 150f;
        public float minVerticalAngle = 5f;
        public float maxVerticalAngle = 80f;

        [Header("Offset")]
        public Vector3 targetOffset = new Vector3(0, 1.5f, 0);

        private float yaw = 0f;
        private float pitch = 30f;
        private bool isActive = false;

        public void Activate(Transform playerTarget)
        {
            target = playerTarget;
            isActive = true;
            enabled = true;
            // 現在のカメラ方向からyaw/pitchを初期化
            if (target != null)
            {
                Vector3 dir = transform.position - (target.position + targetOffset);
                currentDistance = dir.magnitude;
                yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                pitch = Mathf.Asin(dir.y / currentDistance) * Mathf.Rad2Deg;
            }
        }

        public void Deactivate()
        {
            isActive = false;
            enabled = false;
        }

        void LateUpdate()
        {
            if (!isActive || target == null) return;

            // スクロールズーム
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                currentDistance -= scroll * zoomSpeed;
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
            }

            // 右クリックオービット
            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * orbitSpeed * Time.deltaTime;
                pitch -= Input.GetAxis("Mouse Y") * orbitSpeed * Time.deltaTime;
                pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);
            }

            // カメラ位置を計算
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 offset = rotation * new Vector3(0, 0, -currentDistance);
            Vector3 lookAt = target.position + targetOffset;

            transform.position = lookAt + offset;
            transform.LookAt(lookAt);
        }
    }
}
