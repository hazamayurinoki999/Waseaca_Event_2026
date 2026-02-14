using UnityEngine;

namespace EscapeGame.Player
{
    /// <summary>
    /// プロシージャル歩行アニメーション
    /// CharacterControllerの移動速度に応じて脚を前後にスイングさせる。
    /// 腕も逆位相で揺らし、頭を軽くバウンスさせる。
    /// </summary>
    public class SimpleWalkAnimation : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float swingSpeed = 8f;    // スイング速度
        public float legSwingAngle = 25f; // 脚の振り幅(度)
        public float armSwingAngle = 15f; // 腕の振り幅(度)
        public float headBobAmount = 0.03f; // 頭の上下動
        public float bodySwayAmount = 2f;   // 体の左右傾き

        private Transform legL, legR, armL, armR, head, body;
        private Vector3 headBasePos;
        private CharacterController cc;
        private float animTime;

        void Start()
        {
            cc = GetComponent<CharacterController>();
            
            // AnimeBody の子を探す
            Transform vis = transform.Find("AnimeBody");
            if (vis == null) return;

            legL = vis.Find("Leg_L");
            legR = vis.Find("Leg_R");
            armL = vis.Find("Arm_L");
            armR = vis.Find("Arm_R");
            head = vis.Find("Head");
            body = vis.Find("Torso");

            if (head != null) headBasePos = head.localPosition;
        }

        void Update()
        {
            if (cc == null) return;

            // 水平速度を取得
            Vector3 horizontalVel = new Vector3(cc.velocity.x, 0, cc.velocity.z);
            float speed = horizontalVel.magnitude;

            if (speed > 0.5f)
            {
                // 動いている: アニメーション実行
                animTime += Time.deltaTime * swingSpeed * Mathf.Clamp01(speed / 6f);
                float sin = Mathf.Sin(animTime);
                float cos = Mathf.Cos(animTime);

                // 脚: 前後スイング (左右で逆位相)
                if (legL != null)
                    legL.localRotation = Quaternion.Euler(sin * legSwingAngle, 0, 0);
                if (legR != null)
                    legR.localRotation = Quaternion.Euler(-sin * legSwingAngle, 0, 0);

                // 腕: 脚と逆位相
                if (armL != null)
                    armL.localRotation = Quaternion.Euler(-sin * armSwingAngle, 0, 0);
                if (armR != null)
                    armR.localRotation = Quaternion.Euler(sin * armSwingAngle, 0, 0);

                // 頭: 軽いバウンス
                if (head != null)
                    head.localPosition = headBasePos + new Vector3(0, Mathf.Abs(cos) * headBobAmount, 0);

                // 体: 軽い左右の揺れ
                if (body != null)
                    body.localRotation = Quaternion.Euler(0, 0, sin * bodySwayAmount);
            }
            else
            {
                // 停止時: ゆっくりアイドルに戻す
                animTime = 0;
                if (legL != null) legL.localRotation = Quaternion.Slerp(legL.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (legR != null) legR.localRotation = Quaternion.Slerp(legR.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (armL != null) armL.localRotation = Quaternion.Slerp(armL.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (armR != null) armR.localRotation = Quaternion.Slerp(armR.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (head != null) head.localPosition = Vector3.Lerp(head.localPosition, headBasePos, Time.deltaTime * 5f);
                if (body != null) body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.identity, Time.deltaTime * 5f);
            }
        }
    }
}
