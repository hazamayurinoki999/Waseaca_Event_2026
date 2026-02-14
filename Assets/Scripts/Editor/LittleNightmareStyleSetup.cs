using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using EscapeGame.Core;
using EscapeGame.UI;
using EscapeGame.NPC;
using EscapeGame.Player;
using EscapeGame.Exploration;
using System.IO;
using System.Collections.Generic;

namespace EscapeGame.Editor
{
    /// <summary>
    /// リトルナイトメア風のシーンセットアップ (v3.29)
    /// ・ランプ式階段: CharacterControllerが確実に登れるスロープ + 装飾的な段差ビジュアル
    /// ・アニメ風キャラクター: プリミティブ人型 + プロシージャル歩行アニメーション
    /// ・部屋修正: スポーン位置を床面に合わせて落下を防止
    /// ・アセット配置: ロッカー、ポスター、蛍光灯、掃除道具を廊下に配置
    /// </summary>
    public class LittleNightmareStyleSetup
    {
        private const string ASSET_PATH = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/";
        private const string TEX_PATH = "Assets/PurchasedAssets/JP_School classroom_V2/Textures/";
        
        private const float FLOOR_H = 8f; 
        private const float HALL_W = 100f; 
        private const float HALL_D = 14f;

        [MenuItem("脱出ゲーム/🌙 リトルナイトメア風シーン作成")]
        public static void CreateLittleNightmareScene()
        {
            if (EditorApplication.isPlaying) return;
            if (EditorUtility.DisplayDialog("シーン作成 (v3.29)", 
                "ランプ式階段・アニメキャラ・部屋修正版を生成します。", "作成", "キャンセル"))
            {
                CreateScene();
            }
        }

        private static void CreateScene()
        {
            EnsureDoorPrefabHasCollider();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetupCoreSystems();
            SetupAtmosphere(); 
            SetupCamera();
            
            GameObject player = CreateAnimePlayer(new Vector3(-45f, 1.0f, -3f));

            Dictionary<string, Transform> roomEntrances = new Dictionary<string, Transform>();
            Dictionary<string, GameObject> hallwayDoors = new Dictionary<string, GameObject>();

            for (int f = 1; f <= 3; f++)
            {
                try {
                    GameObject fObj = new GameObject($"{f}F_Hallway");
                    Vector3 hallPos = new Vector3(0, (f - 1) * FLOOR_H, 0);
                    BuildHallway(fObj.transform, hallPos, f, hallwayDoors);
                } catch (System.Exception e) {
                    Debug.LogError($"{f}Fの廊下生成に失敗: " + e.Message + "\n" + e.StackTrace);
                }
            }

            for (int f = 1; f <= 3; f++) {
                for (int r = 1; r <= 3; r++) {
                    string id = $"{f}-{r}";
                    try {
                        GameObject roomObj = new GameObject($"Room_{id}");
                        Vector3 roomPos = new Vector3(f * 200f + r * 80f, 1000f, 0); 
                        roomEntrances[id] = BuildPuzzleRoom(roomObj.transform, roomPos, id, 
                            hallwayDoors.ContainsKey(id) ? hallwayDoors[id] : null);
                    } catch (System.Exception e) {
                        Debug.LogError($"部屋 {id} の生成に失敗: " + e.Message);
                    }
                }
            }

            foreach (var doorKvp in hallwayDoors) {
                if (roomEntrances.ContainsKey(doorKvp.Key)) {
                    var portal = doorKvp.Value.GetComponent<RoomPortal>();
                    if (portal != null) portal.targetPoint = roomEntrances[doorKvp.Key];
                }
            }

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainGame.unity");
            Debug.Log("✅ v3.29 Ramp stairs + anime character + room fix complete.");
        }

        // ================================================================
        // 廊下の構築
        // ================================================================
        private static void BuildHallway(Transform parent, Vector3 pos, int floor, 
            Dictionary<string, GameObject> doorLib)
        {
            parent.position = pos;
            
            // 吹き抜け X範囲
            float stairXStart = 10f; 
            float stairXEnd = 22f;
            Color baseColor = new Color(0.12f, 0.12f, 0.15f);
            string texPath = TEX_PATH + "classroom_floor01_7.png";

            // 床
            if (floor == 1) {
                var f1 = CreateBox("Floor_1F", parent, new Vector3(0, -0.15f, 0), 
                    new Vector3(HALL_W, 0.3f, HALL_D), baseColor);
                ApplyTextureSafe(f1, texPath, new Vector2(20f, 3f));
            } else {
                float leftW = (HALL_W / 2) + stairXStart;
                var fl = CreateBox("Floor_L", parent, 
                    new Vector3(-HALL_W/2 + leftW/2, -0.15f, 0), 
                    new Vector3(leftW, 0.3f, HALL_D), baseColor);
                ApplyTextureSafe(fl, texPath, new Vector2(leftW/5f, 3f));

                float rightW = (HALL_W / 2) - stairXEnd;
                var fr = CreateBox("Floor_R", parent, 
                    new Vector3(HALL_W/2 - rightW/2, -0.15f, 0), 
                    new Vector3(rightW, 0.3f, HALL_D), baseColor);
                ApplyTextureSafe(fr, texPath, new Vector2(rightW/5f, 3f));
            }

            // 天井 (3階のみ)
            if (floor == 3) {
                CreateBox("Roof", parent, new Vector3(0, 8.0f, 0), 
                    new Vector3(HALL_W, 0.3f, HALL_D), baseColor);
            }
            
            // 壁
            float wallTh = 0.5f;
            float backZ = HALL_D/2 - wallTh/2;
            CreateBox("BackWall", parent, new Vector3(0, 4f, backZ), 
                new Vector3(HALL_W, 10f, wallTh), new Color(0.18f, 0.18f, 0.22f));
            CreateBox("EndWall_L", parent, new Vector3(-50f, 4f, 0), 
                new Vector3(1f, 10f, HALL_D), new Color(0.15f, 0.15f, 0.18f));
            CreateBox("EndWall_R", parent, new Vector3(50f, 4f, 0), 
                new Vector3(1f, 10f, HALL_D), new Color(0.15f, 0.15f, 0.18f));

            // 手前の落下防止壁 (不可視)
            var frontWall = CreateBox("FrontSafetyWall", parent, 
                new Vector3(0, 4f, -HALL_D/2 - 1.0f), 
                new Vector3(HALL_W, 30f, 1.0f), Color.white);
            frontWall.GetComponent<MeshRenderer>().enabled = false;

            float doorZ = backZ - wallTh/2;

            // ドア
            float[] doorX = { -35f, -10f, 38f };
            for (int i = 0; i < 3; i++) {
                string id = $"{floor}-{i+1}";
                var d = CreatePortalDoor(parent, new Vector3(doorX[i], 0, doorZ - 0.05f), id);
                if (d != null) {
                    doorLib[id] = d;
                    Create3DSign(parent, new Vector3(doorX[i] - 2.8f, 5.0f, doorZ - 1.2f), id);
                }
            }

            // 照明
            for (float x = -HALL_W/2 + 10f; x < HALL_W/2; x += 12f) {
                if (x > stairXStart - 2 && x < stairXEnd + 2) continue;
                var lightObj = new GameObject("CeilingLight");
                lightObj.transform.SetParent(parent, false);
                lightObj.transform.localPosition = new Vector3(x, 7.5f, 0);
                var l = lightObj.AddComponent<Light>(); 
                l.type = LightType.Point;
                l.range = 30f; l.intensity = 1.4f; 
                l.color = new Color(0.6f, 1f, 0.6f); 
            }

            // アセット配置
            PopulateHallwayAssets(parent, floor, doorZ);

            // 階段 (ランプ式 V18)
            CreateRampStairwell(parent, floor, new Vector3(16f, 0, -3f));
        }

        // ================================================================
        // アセット配置
        // ================================================================
        private static void PopulateHallwayAssets(Transform parent, int floor, float wallZ)
        {
            float lockerZ = wallZ - 0.8f;
            for (float x = -45f; x < -15f; x += 4f) {
                SpawnAsset(ASSET_PATH + "locker01_close.prefab", parent, 
                    new Vector3(x, 0, lockerZ), new Vector3(0, 180, 0), Vector3.one * 1.2f);
            }
            for (float x = 28f; x < 48f; x += 4f) {
                SpawnAsset(ASSET_PATH + "locker01_close.prefab", parent, 
                    new Vector3(x, 0, lockerZ), new Vector3(0, 180, 0), Vector3.one * 1.2f);
            }
            SpawnAsset(ASSET_PATH + "clock01.prefab", parent, 
                new Vector3(-25f, 6.0f, wallZ - 0.3f), new Vector3(0, 180, 0), Vector3.one * 1.5f);
            string[] trashPrefabs = { "trashbox01_blue1.prefab", "trashbox01_gray1.prefab" };
            SpawnAsset(ASSET_PATH + trashPrefabs[floor % 2], parent, 
                new Vector3(-33f, 0, -2f), Vector3.zero, Vector3.one * 1.5f);
            SpawnAsset(ASSET_PATH + trashPrefabs[(floor + 1) % 2], parent, 
                new Vector3(36f, 0, -2f), Vector3.zero, Vector3.one * 1.5f);
            SpawnAsset(ASSET_PATH + "broom01_1.prefab", parent, 
                new Vector3(-48f, 0, lockerZ - 0.5f), new Vector3(0, 0, 5f), Vector3.one * 1.5f);
            SpawnAsset(ASSET_PATH + "poster01_1_1.prefab", parent, 
                new Vector3(-20f, 4.5f, wallZ - 0.1f), new Vector3(0, 180, 0), Vector3.one * 2f);
            SpawnAsset(ASSET_PATH + "poster01_2_1.prefab", parent, 
                new Vector3(30f, 4.5f, wallZ - 0.1f), new Vector3(0, 180, 0), Vector3.one * 2f);
            for (float x = -40f; x < 45f; x += 15f) {
                if (x > 8f && x < 24f) continue;
                SpawnAsset(ASSET_PATH + "lamp02.prefab", parent, 
                    new Vector3(x, 7.8f, 0), Vector3.zero, Vector3.one * 1.5f);
            }
        }

        // ================================================================
        // ランプ式階段 V18 (確実に歩行可能)
        // ================================================================
        // 
        // 設計思想:
        //   CharacterControllerは個別のキューブ段差 (0.333m) を超えられない
        //   (stepOffset = 0.3 がデフォルト)。
        //   → 解決策: 「見えない傾斜ランプ」の上を歩かせ、
        //     視覚的には「装飾用の段差キューブ」を重ねて置く。
        //
        //   フライト1: Z方向に奥へ登る (Y: 0→4)
        //   踊り場:   広い平面 (Y=4)
        //   フライト2: Z方向に手前へ登る (Y: 4→8)
        //   接続ブリッジ: 上階の床に接続
        //
        private static void CreateRampStairwell(Transform parent, int floor, Vector3 sPos)
        {
            Color stepColor = new Color(0.32f, 0.28f, 0.25f); 
            Color landingColor = new Color(0.28f, 0.24f, 0.20f);
            Color railColor = new Color(0.08f, 0.08f, 0.08f);

            float rampLen = 10f;   // ランプの水平距離(Z方向)
            float rampRise = 4.0f; // 高さの差
            float rampW = 4.0f;
            float slopeAngle = Mathf.Atan2(rampRise, rampLen) * Mathf.Rad2Deg; // 21.8度

            // === フライト1: ランプ (歩行用コライダー) ===
            // Z: sPos.z → sPos.z + rampLen, Y: sPos.y → sPos.y + rampRise
            {
                float flight1X = -2.5f; // sPos相対
                GameObject ramp1 = CreateBox("Ramp1_Collider", parent, 
                    sPos + new Vector3(flight1X, rampRise/2, rampLen/2), 
                    new Vector3(rampW, 0.15f, rampLen / Mathf.Cos(slopeAngle * Mathf.Deg2Rad)),
                    stepColor);
                ramp1.transform.localRotation = Quaternion.Euler(slopeAngle, 0, 0);
                // レンダラーを消して不可視にする（段差ビジュアルが上に乗る）
                ramp1.GetComponent<MeshRenderer>().enabled = false;

                // 装飾用の段差 (コライダーなし)
                int numSteps = 12;
                for (int i = 0; i < numSteps; i++) {
                    float t = (float)i / numSteps;
                    float sy = t * rampRise;
                    float sz = t * rampLen;
                    var step = CreateBox($"F1_VisStep{i}", parent, 
                        sPos + new Vector3(flight1X, sy + 0.15f, sz + rampLen / numSteps / 2), 
                        new Vector3(rampW - 0.05f, 0.3f, rampLen / numSteps - 0.02f), 
                        stepColor);
                    UnityEngine.Object.DestroyImmediate(step.GetComponent<BoxCollider>());
                }

                // 手摺1 (外側)
                float railH = 1.0f;
                float railMidY = rampRise/2 + railH/2 + 0.15f;
                float railMidZ = rampLen/2;
                var rail1 = CreateBox("Rail1", parent, 
                    sPos + new Vector3(flight1X - rampW/2 - 0.08f, railMidY, railMidZ), 
                    new Vector3(0.06f, railH, rampLen), railColor);
                rail1.transform.localRotation = Quaternion.Euler(slopeAngle, 0, 0);
                // 内側の手摺
                var rail1b = CreateBox("Rail1_Inner", parent, 
                    sPos + new Vector3(flight1X + rampW/2 + 0.08f, railMidY, railMidZ), 
                    new Vector3(0.06f, railH, rampLen), railColor);
                rail1b.transform.localRotation = Quaternion.Euler(slopeAngle, 0, 0);
            }

            // === 踊り場 ===
            float landingZ_start = rampLen + 0.1f;
            float landingDepth = 4.0f;
            float landingW = 10.0f;
            CreateBox("Landing", parent, 
                sPos + new Vector3(0f, 4.0f, landingZ_start + landingDepth/2), 
                new Vector3(landingW, 0.3f, landingDepth), landingColor);
            // 踊り場の手摺 (奥側)
            CreateBox("LandingRail_Back", parent, 
                sPos + new Vector3(0f, 4.0f + 0.6f, landingZ_start + landingDepth - 0.05f), 
                new Vector3(landingW, 1.0f, 0.06f), railColor);

            // === フライト2: ランプ (歩行用コライダー) ===
            // 踊り場から手前に戻りながら上がる (Z: 減少方向)
            {
                float flight2X = 2.5f;
                float f2_startZ = landingZ_start + landingDepth - 0.1f;
                // Z: f2_startZ → f2_startZ - rampLen, Y: 4 → 8
                GameObject ramp2 = CreateBox("Ramp2_Collider", parent, 
                    sPos + new Vector3(flight2X, 4.0f + rampRise/2, f2_startZ - rampLen/2), 
                    new Vector3(rampW, 0.15f, rampLen / Mathf.Cos(slopeAngle * Mathf.Deg2Rad)),
                    stepColor);
                ramp2.transform.localRotation = Quaternion.Euler(-slopeAngle, 0, 0);
                ramp2.GetComponent<MeshRenderer>().enabled = false;

                // 装飾用の段差
                int numSteps = 12;
                for (int i = 0; i < numSteps; i++) {
                    float t = (float)i / numSteps;
                    float sy = 4.0f + t * rampRise;
                    float sz = f2_startZ - t * rampLen;
                    var step = CreateBox($"F2_VisStep{i}", parent, 
                        sPos + new Vector3(flight2X, sy + 0.15f, sz - rampLen / numSteps / 2), 
                        new Vector3(rampW - 0.05f, 0.3f, rampLen / numSteps - 0.02f), 
                        stepColor);
                    UnityEngine.Object.DestroyImmediate(step.GetComponent<BoxCollider>());
                }

                // 手摺2
                float railH = 1.0f;
                float railMidY = 4.0f + rampRise/2 + railH/2 + 0.15f;
                float railMidZ = f2_startZ - rampLen/2;
                var rail2 = CreateBox("Rail2", parent, 
                    sPos + new Vector3(flight2X + rampW/2 + 0.08f, railMidY, railMidZ), 
                    new Vector3(0.06f, railH, rampLen), railColor);
                rail2.transform.localRotation = Quaternion.Euler(-slopeAngle, 0, 0);
                var rail2b = CreateBox("Rail2_Inner", parent, 
                    sPos + new Vector3(flight2X - rampW/2 - 0.08f, railMidY, railMidZ), 
                    new Vector3(0.06f, railH, rampLen), railColor);
                rail2b.transform.localRotation = Quaternion.Euler(-slopeAngle, 0, 0);

                // === 接続ブリッジ (上階の床へ) ===
                // フライト2の頂上: X=sPos.x + 2.5 + 2 = 20.5, Z ≈ sPos.z + f2_startZ - rampLen, Y=8
                float topZ = f2_startZ - rampLen;
                // stairXEnd = 22 → ブリッジで 22 まで繋ぐ
                float bridgeStartX = flight2X + rampW/2;
                float bridgeEndX = 22f - sPos.x;
                float bridgeW_calc = bridgeEndX - bridgeStartX;
                if (bridgeW_calc > 0.1f) {
                    CreateBox("TopBridge", parent, 
                        sPos + new Vector3((bridgeStartX + bridgeEndX)/2, 8.0f, topZ), 
                        new Vector3(bridgeW_calc + 1.0f, 0.3f, rampW + 2.0f), landingColor);
                }
            }
        }

        // ================================================================
        // アニメ風プレイヤー(プロシージャル歩行アニメ付き)
        // ================================================================
        private static GameObject CreateAnimePlayer(Vector3 pos)
        {
            GameObject p = new GameObject("Player_v329"); 
            p.tag = "Player"; 
            p.transform.position = pos;

            // CharacterController の設定
            var cc = p.AddComponent<CharacterController>();
            cc.stepOffset = 0.6f;    // 段差を超えやすく
            cc.slopeLimit = 50f;     // スロープを登りやすく
            cc.center = new Vector3(0, 1.0f, 0);
            cc.height = 2.0f;
            cc.radius = 0.3f;

            var pc = p.AddComponent<PlayerController3D>();
            SerializedObject pSo = new SerializedObject(pc); pSo.Update();
            pSo.FindProperty("walkSpeed").floatValue = 6.4f;
            pSo.FindProperty("runSpeed").floatValue = 11.0f;
            pSo.ApplyModifiedProperties();

            // アニメ風ビジュアル
            GameObject vis = new GameObject("AnimeBody");
            vis.transform.SetParent(p.transform, false);
            vis.transform.localPosition = Vector3.zero;

            Color skinColor = new Color(0.95f, 0.82f, 0.72f);
            Color hairColor = new Color(0.15f, 0.08f, 0.25f);  // 紫っぽい黒髪
            Color uniformTop = new Color(0.15f, 0.18f, 0.35f);  // 紺セーラー
            Color uniformSkirt = new Color(0.12f, 0.12f, 0.25f); // 濃紺
            Color shoeColor = new Color(0.08f, 0.05f, 0.03f);

            // 頭 (大きめ、アニメ比率)
            MakePrim("Head", vis.transform, PrimitiveType.Sphere,
                new Vector3(0, 1.55f, 0), new Vector3(0.38f, 0.4f, 0.35f), skinColor);
            // 髪 (頭より少し大きい球)
            MakePrim("Hair_Back", vis.transform, PrimitiveType.Sphere,
                new Vector3(0, 1.62f, -0.05f), new Vector3(0.42f, 0.32f, 0.4f), hairColor);
            // 前髪
            MakePrim("Hair_Front", vis.transform, PrimitiveType.Cube,
                new Vector3(0, 1.72f, 0.12f), new Vector3(0.36f, 0.08f, 0.1f), hairColor);
            // 目 (左)
            MakePrim("Eye_L", vis.transform, PrimitiveType.Sphere,
                new Vector3(-0.08f, 1.55f, 0.16f), new Vector3(0.06f, 0.08f, 0.03f), 
                new Color(0.1f, 0.5f, 0.9f));
            // 目 (右)
            MakePrim("Eye_R", vis.transform, PrimitiveType.Sphere,
                new Vector3(0.08f, 1.55f, 0.16f), new Vector3(0.06f, 0.08f, 0.03f), 
                new Color(0.1f, 0.5f, 0.9f));

            // 胴体 (セーラー服の上半身)
            MakePrim("Torso", vis.transform, PrimitiveType.Cube,
                new Vector3(0, 1.15f, 0), new Vector3(0.35f, 0.4f, 0.2f), uniformTop);
            // セーラーの白い襟
            MakePrim("Collar", vis.transform, PrimitiveType.Cube,
                new Vector3(0, 1.30f, 0.05f), new Vector3(0.38f, 0.08f, 0.22f), Color.white);

            // スカート (台形っぽく、キューブで表現)
            MakePrim("Skirt", vis.transform, PrimitiveType.Cube,
                new Vector3(0, 0.88f, 0), new Vector3(0.38f, 0.2f, 0.25f), uniformSkirt);

            // 左腕
            MakePrim("Arm_L", vis.transform, PrimitiveType.Capsule,
                new Vector3(-0.24f, 1.12f, 0), new Vector3(0.08f, 0.22f, 0.08f), skinColor);
            // 右腕
            MakePrim("Arm_R", vis.transform, PrimitiveType.Capsule,
                new Vector3(0.24f, 1.12f, 0), new Vector3(0.08f, 0.22f, 0.08f), skinColor);

            // 左脚
            MakePrim("Leg_L", vis.transform, PrimitiveType.Capsule,
                new Vector3(-0.08f, 0.45f, 0), new Vector3(0.1f, 0.4f, 0.1f), skinColor);
            // 右脚
            MakePrim("Leg_R", vis.transform, PrimitiveType.Capsule,
                new Vector3(0.08f, 0.45f, 0), new Vector3(0.1f, 0.4f, 0.1f), skinColor);

            // 靴
            MakePrim("Shoe_L", vis.transform, PrimitiveType.Cube,
                new Vector3(-0.08f, 0.05f, 0.03f), new Vector3(0.1f, 0.1f, 0.15f), shoeColor);
            MakePrim("Shoe_R", vis.transform, PrimitiveType.Cube,
                new Vector3(0.08f, 0.05f, 0.03f), new Vector3(0.1f, 0.1f, 0.15f), shoeColor);

            // 歩行アニメーション用コンポーネントを追加
            p.AddComponent<SimpleWalkAnimation>();

            // カメラ設定
            var cam = UnityEngine.Camera.main;
            if (cam != null) {
                cam.clearFlags = CameraClearFlags.SolidColor; 
                cam.backgroundColor = new Color(0.01f, 0.04f, 0.01f);
                var cm = cam.GetComponent<CameraManager>();
                if (cm != null) {
                    cm.SetTarget(p.transform);
                    SerializedObject so = new SerializedObject(cm); so.Update();
                    so.FindProperty("hallwayOffset").vector3Value = new Vector3(0, 3.5f, -9f); 
                    so.FindProperty("stairOffset").vector3Value = new Vector3(0f, 2.5f, -4.5f);
                    so.ApplyModifiedProperties();
                    cm.SetPerspective(CameraPerspective.Hallway, true);
                }
            }
            return p;
        }

        private static GameObject MakePrim(string name, Transform parent, 
            PrimitiveType type, Vector3 localPos, Vector3 localScale, Color color)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = localScale;
            obj.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = color };
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }

        // ================================================================
        // 部屋 (教室アセット使用、スポーン位置修正)
        // ================================================================
        private static Transform BuildPuzzleRoom(Transform parent, Vector3 pos, string id, GameObject hallwayDoor)
        {
            parent.position = pos;

            // 十分に大きい床 (Y=-0.15, 上面Y=0)
            CreateBox("RoomFloor", parent, new Vector3(0, -0.15f, 0), 
                new Vector3(50f, 0.3f, 50f), new Color(0.15f, 0.12f, 0.1f));

            // 教室アセットを配置
            SpawnAsset(ASSET_PATH + "classroom01_8x10x3.5m.prefab", parent, 
                Vector3.zero, Vector3.zero, Vector3.one);

            // 教室内に机・椅子を配置
            for (int row = 0; row < 4; row++) {
                for (int col = 0; col < 5; col++) {
                    float dx = -3f + col * 1.8f;
                    float dz = -2f + row * 2.0f;
                    SpawnAsset(ASSET_PATH + "desk01_1.prefab", parent, 
                        new Vector3(dx, 0, dz), Vector3.zero, Vector3.one);
                    SpawnAsset(ASSET_PATH + "chair01_1.prefab", parent, 
                        new Vector3(dx, 0, dz - 0.5f), Vector3.zero, Vector3.one);
                }
            }

            // 黒板
            SpawnAsset(ASSET_PATH + "blackboard01_1.prefab", parent, 
                new Vector3(0, 1.5f, 4.5f), new Vector3(0, 180, 0), Vector3.one);

            // 出口ドア
            if (hallwayDoor != null) {
                var ex = SpawnAsset(ASSET_PATH + "door01_B.prefab", parent, 
                    new Vector3(0, 0, -4.8f), new Vector3(0, 180, 0), Vector3.one * 2.2f);
                if (ex != null) {
                    var portal = ex.AddComponent<RoomPortal>();
                    portal.targetPoint = hallwayDoor.transform;
                    portal.interactionDistance = 10f;
                }
            }

            // スポーンポイント (床のすぐ上、Y=0.5)
            var sp = new GameObject("SpawnPoint"); 
            sp.transform.SetParent(parent, false);
            sp.transform.localPosition = new Vector3(0, 0.5f, -3.5f); 
            return sp.transform;
        }

        // ================================================================
        // ユーティリティ
        // ================================================================
        private static void ApplyTextureSafe(GameObject obj, string path, Vector2 tiling)
        {
            var r = obj.GetComponent<Renderer>();
            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (tex != null) {
                Material m = new Material(Shader.Find("Standard"));
                m.mainTexture = tex; m.mainTextureScale = tiling;
                m.color = new Color(0.6f, 0.6f, 0.6f); 
                r.sharedMaterial = m;
                MaterialFixer.FixMaterialsRecursively(obj);
            } else {
                r.sharedMaterial = new Material(Shader.Find("Standard")) { 
                    color = new Color(0.12f, 0.12f, 0.15f) };
            }
        }

        private static GameObject CreatePortalDoor(Transform p, Vector3 pos, string label)
        {
            var d = SpawnAsset(ASSET_PATH + "door01_A.prefab", p, pos, Vector3.zero, Vector3.one * 2.2f);
            if (d == null) return null;
            BoxCollider bc = d.GetComponent<BoxCollider>() ?? d.AddComponent<BoxCollider>();
            bc.size = new Vector3(3f, 5f, 3f); bc.center = new Vector3(0, 2.5f, -0.5f);
            var interact = d.AddComponent<InteractableObject>();
            interact.displayName = label + "組の扉"; interact.objectId = "door_" + label;
            var rp = d.AddComponent<RoomPortal>();
            rp.interactionDistance = 10f;
            return d;
        }

        private static void EnsureDoorPrefabHasCollider()
        {
            string path = ASSET_PATH + "door01_A.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return;
            if (prefab.GetComponent<BoxCollider>() == null) {
                var contents = PrefabUtility.LoadPrefabContents(path);
                if (contents.GetComponent<BoxCollider>() == null) {
                    var bc = contents.AddComponent<BoxCollider>();
                    bc.size = new Vector3(1.2f, 2.2f, 0.2f); 
                    bc.center = new Vector3(0, 1.1f, 0);
                    PrefabUtility.SaveAsPrefabAsset(contents, path);
                }
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }

        private static GameObject CreateBox(string name, Transform p, Vector3 lPos, Vector3 s, Color c)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name; cube.transform.SetParent(p, false);
            cube.transform.localPosition = lPos; cube.transform.localScale = s;
            cube.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = c };
            return cube;
        }

        private static void Create3DSign(Transform p, Vector3 pos, string id)
        {
            var sign = CreateBox("Sign", p, pos, new Vector3(0.1f, 0.6f, 1.4f), 
                new Color(0.9f, 0.9f, 0.9f));
            var t = new GameObject("Text"); 
            t.transform.SetParent(sign.transform, false);
            t.transform.localPosition = new Vector3(0.6f, 0, 0); 
            t.transform.localRotation = Quaternion.Euler(0, 90, 0);
            var tm = t.AddComponent<TextMesh>(); 
            tm.text = id; tm.fontSize = 80; tm.characterSize = 0.05f; 
            tm.anchor = TextAnchor.MiddleCenter; tm.color = Color.black;
        }

        private static void SetupAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.01f, 0.05f, 0.01f);
            RenderSettings.fogMode = FogMode.Exponential; 
            RenderSettings.fogDensity = 0.12f;
            var dl = GameObject.Find("Directional Light")?.GetComponent<Light>();
            if (dl != null) dl.intensity = 0.08f;

            var dustObj = new GameObject("DustParticles");
            dustObj.transform.position = new Vector3(0, 4, 0);
            var ps = dustObj.AddComponent<ParticleSystem>();
            var psr = dustObj.GetComponent<ParticleSystemRenderer>();
            psr.material = new Material(Shader.Find("Particles/Standard Unlit"));
            var main = ps.main;
            main.startColor = new Color(1.0f, 1.0f, 0.9f, 0.85f); 
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f); 
            main.startSpeed = 0.06f;
            main.maxParticles = 2000;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission; emission.rateOverTime = 150; 
            var shape = ps.shape; 
            shape.shapeType = ParticleSystemShapeType.Box; 
            shape.scale = new Vector3(100, 10, 12);
            var noise = ps.noise; 
            noise.enabled = true; noise.strength = 1.2f; noise.frequency = 0.8f;
            ps.Play();
        }

        private static void SetupCoreSystems()
        {
            if (UnityEngine.Object.FindFirstObjectByType<GameManager>() != null) return;
            var s = new GameObject("_GameSystems");
            s.AddComponent<GameManager>(); s.AddComponent<FlagManager>();
            var c = new GameObject("Canvas");
            c.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            c.AddComponent<CanvasScaler>(); c.AddComponent<GraphicRaycaster>();
            c.AddComponent<UIManager>();
        }

        private static void SetupCamera()
        {
            var cam = UnityEngine.Camera.main;
            if (cam.gameObject.GetComponent<CameraManager>() == null)
                cam.gameObject.AddComponent<CameraManager>();
        }

        private static GameObject SpawnAsset(string path, Transform p, Vector3 pos, Vector3 rot, Vector3 scale)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (pf == null) return null;
            var i = PrefabUtility.InstantiatePrefab(pf) as GameObject;
            i.transform.SetParent(p, false); 
            i.transform.localPosition = pos; 
            i.transform.localEulerAngles = rot; 
            i.transform.localScale = scale;
            MaterialFixer.FixMaterialsRecursively(i);
            return i;
        }
    }
}
