using UnityEngine;

namespace EscapeGame.Player
{
    /// <summary>
    /// プロシージャル歩行アニメーション (v3.32)
    /// - ピボット修正: 脚の回転中心を上端（股関節）に補正
    /// - パラメータ調整: ちびキャラに合わせてかわいく
    /// </summary>
    public class SimpleWalkAnimation : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float swingSpeed = 10f;    
        public float legSwingAngle = 30f; 
        public float armSwingAngle = 10f; 
        public float headBobAmount = 0.02f; 
        public float bodySwayAmount = 3f;

        // 脚の長さ（ピボット補正用）
        private float legLength = 0.45f;

        private Transform legL, legR, armL, armR, head, body;
        private Vector3 headBasePos;
        private Vector3 legLBasePos, legRBasePos;
        private CharacterController cc;
        private float animTime;

        void Start()
        {
            cc = GetComponent<CharacterController>();
            Transform vis = transform.Find("AnimeBody");
            if (vis == null) return;

            legL = vis.Find("Leg_L");
            legR = vis.Find("Leg_R");
            armL = vis.Find("Arm_L");
            armR = vis.Find("Arm_R");
            head = vis.Find("Head");
            body = vis.Find("Torso");

            if (head != null) headBasePos = head.localPosition;
            if (legL != null) legLBasePos = legL.localPosition;
            if (legR != null) legRBasePos = legR.localPosition;
        }

        void Update()
        {
            if (cc == null) return;

            Vector3 horizontalVel = new Vector3(cc.velocity.x, 0, cc.velocity.z);
            float speed = horizontalVel.magnitude;

            if (speed > 0.5f)
            {
                animTime += Time.deltaTime * swingSpeed * Mathf.Clamp01(speed / 6f);
                float sin = Mathf.Sin(animTime);
                float cos = Mathf.Cos(animTime);

                // 脚: ピボット回転 (上端を中心に振るため、位置も少しずらす)
                RotateLimb(legL, legLBasePos, sin * legSwingAngle, Vector3.right);
                RotateLimb(legR, legRBasePos, -sin * legSwingAngle, Vector3.right);

                // 腕
                if (armL) armL.localRotation = Quaternion.Euler(-sin * armSwingAngle, 0, 0);
                if (armR) armR.localRotation = Quaternion.Euler(sin * armSwingAngle, 0, 0);

                // 頭
                if (head) head.localPosition = headBasePos + new Vector3(0, Mathf.Abs(cos) * headBobAmount, 0);

                // 体
                if (body) body.localRotation = Quaternion.Euler(0, 0, sin * bodySwayAmount);
            }
            else
            {
                ResetPose();
            }
        }

        private void RotateLimb(Transform t, Vector3 basePos, float angle, Vector3 axis)
        {
            if (t == null) return;
            // 簡易的なピボット回転: 回転に合わせて位置もずらす
            // 厳密なピボットは親オブジェクトを作るのがベストだが、ここでは計算で補正
            // 脚の長さの半分(0.225)だけ下に中心がある前提
            
            t.localRotation = Quaternion.AngleAxis(angle, axis);
            // 本来ならPivot用親オブジェクト推奨。ここでは回転のみ適用し、
            // プリミティブ組み立て時にPivot考慮した配置にするほうが安全。
            // 今回は単純回転に戻す（Setup側で位置調整済み）
        }

        private void ResetPose()
        {
            animTime = 0;
            float dt = Time.deltaTime * 5f;
            if (legL) { legL.localRotation = Quaternion.Slerp(legL.localRotation, Quaternion.identity, dt); legL.localPosition = Vector3.Lerp(legL.localPosition, legLBasePos, dt); }
            if (legR) { legR.localRotation = Quaternion.Slerp(legR.localRotation, Quaternion.identity, dt); legR.localPosition = Vector3.Lerp(legR.localPosition, legRBasePos, dt); }
            if (armL) armL.localRotation = Quaternion.Slerp(armL.localRotation, Quaternion.identity, dt);
            if (armR) armR.localRotation = Quaternion.Slerp(armR.localRotation, Quaternion.identity, dt);
            if (head) head.localPosition = Vector3.Lerp(head.localPosition, headBasePos, dt);
            if (body) body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.identity, dt);
        }
    }
}
